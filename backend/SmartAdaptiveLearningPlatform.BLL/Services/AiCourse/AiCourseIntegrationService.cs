using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartAdaptiveLearningPlatform.DAL;
using Stripe;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AiCourseIntegrationService : IAiCourseIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;

        public AiCourseIntegrationService(HttpClient httpClient, IConfiguration configuration, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
        }

        public async Task<AiProcessingResultDto> ProcessLectureAudioAsync(string audioFullPath)
        {
            if (!System.IO.File.Exists(audioFullPath))
                throw new FileNotFoundException("Audio file not found for AI processing.");

            var apiKey = _configuration["HuggingFace:Token"];
            const string hfUrl = "https://router.huggingface.co/hf-inference/models/openai/whisper-large-v3-turbo";

            var result = new AiProcessingResultDto();
            string fullTranscript = string.Empty;

            try
            {
                using var fileStream = new FileStream(audioFullPath, FileMode.Open, FileAccess.Read);
                using var content = new StreamContent(fileStream);

                var fileExtension = Path.GetExtension(audioFullPath).ToLower();
                string contentType = fileExtension switch
                {
                    ".mp3" => "audio/mpeg",
                    ".wav" => "audio/wav",
                    ".flac" => "audio/flac",
                    ".m4a" => "audio/m4a",
                    _ => "audio/wav"
                };
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);

                using var request = new HttpRequestMessage(HttpMethod.Post, hfUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = content;

                _httpClient.Timeout = TimeSpan.FromMinutes(3);
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Hugging Face API Error: {response.StatusCode} - {errorContent}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                if (doc.RootElement.TryGetProperty("text", out var textProp))
                {
                    fullTranscript = textProp.GetString() ?? string.Empty;
                }

                result.FullTranscript = fullTranscript.Trim();


                result.SummaryPointsJson = [];

            }
            catch (Exception ex)
            {
                throw new Exception($"حدث خطأ أثناء معالجة الذكاء الاصطناعي للمحاضرة: {ex.Message}", ex);
            }

            return result;
        }

        public async Task<string> SummarizeTranscriptAsync(string fullTranscript)
        {
            if (string.IsNullOrWhiteSpace(fullTranscript) || fullTranscript == "No transcript available.")
                return "[]";

            var apiKey = _configuration["HuggingFace:Token"];
            const string hfSummaryUrl = "https://router.huggingface.co/hf-inference/models/facebook/bart-large-cnn";

            try
            {
                var payload = new { inputs = fullTranscript };
                var jsonString = JsonSerializer.Serialize(payload);
                using var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

                using var request = new HttpRequestMessage(HttpMethod.Post, hfSummaryUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = content;

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Hugging Face Error: {errorContent}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                if (doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0)
                {
                    var firstElement = doc.RootElement[0];
                    if (firstElement.TryGetProperty("summary_text", out var summaryProp))
                    {
                        string summaryText = summaryProp.GetString() ?? string.Empty;

                        var points = summaryText.Split(new[] { '.', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        var cleanPoints = points.Select(p => p.Trim()).Where(p => p.Length > 5).ToList();

                        return JsonSerializer.Serialize(cleanPoints);
                    }
                }
                return "[]";
            }
            catch
            {
                return "[]";
            }
        }

        public async Task<string> GenerateMindMapAsync(int lectureId)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null || string.IsNullOrWhiteSpace(lecture.FullTranscript))
                return "{}";

            var apiKey = _configuration["HuggingFace:Token"];
            const string hfLlmUrl = "https://router.huggingface.co/v1/chat/completions";

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(3));

                string systemPrompt = @"You are an expert educator and visualizer. Your task is to analyze the provided lecture transcript and organize it into a comprehensive, highly structured mind map.
                You MUST output ONLY a valid, raw JSON object representing this hierarchical tree structure.
                Do NOT include any introductory or concluding text, no markdown block wrappers (such as ```json), and no conversational noise.

                RULES FOR CONTENT & LANGUAGE:
                1. Language Match: Generate the mind map in the SAME language as the input transcript (e.g., if the transcript is in Arabic, all nodes MUST be in Arabic. If English, in English).
                2. Depth: Create at least 3-4 main branches (core topics) under the main topic, and expand each with relevant sub-branches and detail nodes based on the lecture contents.
                3. Conciseness: Node names must be concise phrases (1-5 words max) representing key concepts, not long sentences.

                JSON Schema to follow strictly:
                {
                    ""name"": ""Main Lecture Topic"",
                    ""children"": [
                    {
                        ""name"": ""Core Topic 1"",
                        ""children"": [
                        {
                            ""name"": ""Sub-topic A"",
                            ""children"": []
                        }
                        ]
                    }
                    ]
                }";

                //var payload = new
                //{
                //    inputs = $"<|system|>\n{systemPrompt}\n<|user|>\nTranscript:\n{lecture.FullTranscript}\n<|assistant|>\n",
                //    parameters = new { max_new_tokens = 1500, temperature = 0.3 }
                //};

                var payload = new
                {
                    model = "Qwen/Qwen2.5-7B-Instruct",
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = $"Transcript:\n{lecture.FullTranscript}" }
                    },
                    max_tokens = 3000,
                    temperature = 0.3
                };
                var jsonString = JsonSerializer.Serialize(payload);
                using var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                using var request = new HttpRequestMessage(HttpMethod.Post, hfLlmUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = content;

                var response = await _httpClient.SendAsync(request, cts.Token);
                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    throw new Exception($"HuggingFace API returned {(int)response.StatusCode}: {errorBody}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                string rawAiText = "{}";
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var firstChoice = choices[0];
                    if (firstChoice.TryGetProperty("message", out var message) && message.TryGetProperty("content", out var contentProp))
                    {
                        rawAiText = contentProp.GetString() ?? "{}";
                    }
                }
                string cleanJson = CleanJsonOutput(rawAiText);
                if (string.IsNullOrEmpty(cleanJson))
                    throw new Exception("AI returned invalid JSON that could not be parsed as a mind map.");

                lecture.MindMapJson = cleanJson;
                await _unitOfWork.SaveChangesAsync();

                return cleanJson;
            }
            catch (Exception ex)
            {
                throw new Exception($"MindMap generation failed for lecture {lectureId}: {ex.Message}", ex);
            }
        }


        public async Task<string> GenerateQuizAsync(int lectureId)
        {
            var lecture = await _unitOfWork.Lectures.GetByIdAsync(lectureId);
            if (lecture == null || string.IsNullOrWhiteSpace(lecture.FullTranscript))
                return "[]";

            var apiKey = _configuration["HuggingFace:Token"];
            //const string hfLlmUrl = "[https://router.huggingface.co/hf-inference/models/Qwen/Qwen2.5-7B-Instruct](https://router.huggingface.co/hf-inference/models/Qwen/Qwen2.5-7B-Instruct)";
            const string hfLlmUrl = "https://router.huggingface.co/v1/chat/completions";


            try
            {
                //string systemPrompt = "You are an expert professor. Based on the lecture transcript, generate 5 Multiple Choice Questions (MCQs) for a quiz. You MUST return ONLY a valid raw JSON array of objects matching the following exact properties (case-sensitive): [{\"QuestionText\": \"...\", \"OptionsJson\": \"[\\\"Option 1\\\", \\\"Option 2\\\", \\\"Option 3\\\", \\\"Option 4\\\"]\", \"CorrectAnswer\": \"...\", \"Topic\": \"...\"}]. Do not wrap the response in markdown blocks like ```json. Do not include any conversational text.";

                string systemPrompt = "You are an expert professor. Based on the lecture transcript, generate 5 Multiple Choice Questions (MCQs) for a quiz. You MUST return ONLY a valid raw JSON array of objects matching the following exact properties (case-sensitive): [{\"QuestionText\": \"...\", \"Options\": [\"Option 1\", \"Option 2\", \"Option 3\", \"Option 4\"], \"CorrectAnswer\": \"...\", \"Topic\": \"...\"}]. Do not wrap the response in markdown blocks like ```json. Do not include any conversational text.";

                //var payload = new
                //{
                //    inputs = $"<|system|>\n{systemPrompt}\n<|user|>\nTranscript:\n{lecture.FullTranscript}\n<|assistant|>\n",
                //    parameters = new { max_new_tokens = 2000, temperature = 0.4 }
                //};

                var payload = new
                {
                    model = "Qwen/Qwen2.5-7B-Instruct",
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = $"Transcript:\n{lecture.FullTranscript}" }
                    },
                    max_tokens = 1500,
                    temperature = 0.3
                };

                var jsonString = JsonSerializer.Serialize(payload);
                using var content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                using var request = new HttpRequestMessage(HttpMethod.Post, hfLlmUrl);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                request.Content = content;

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return "[]";

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);

                string rawAiText = "[]";
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var firstChoice = choices[0];
                    if (firstChoice.TryGetProperty("message", out var message) && message.TryGetProperty("content", out var contentProp))
                    {
                        rawAiText = contentProp.GetString() ?? "[]";
                    }
                }

                string cleanJson = CleanJsonOutput(rawAiText);
                if (string.IsNullOrEmpty(cleanJson)) return "[]";

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var generatedQuestions = JsonSerializer.Deserialize<List<GeneratedQuestionDto>>(cleanJson, options);

                if (generatedQuestions != null && generatedQuestions.Count > 0)
                {
                    foreach (var genQ in generatedQuestions)
                    {
                        var finalOptions = genQ.Options != null && genQ.Options.Any()
                            ? genQ.Options
                            : new List<string> { "Option A", "Option B", "Option C", "Option D" };

                        var questionEntity = new Question
                        {
                            LectureId = lectureId,
                            QuestionText = genQ.QuestionText,
                            OptionsJson = JsonSerializer.Serialize(finalOptions),
                            CorrectAnswer = genQ.CorrectAnswer,
                            Topic = genQ.Topic
                        };

                        _unitOfWork.Questions.Create(questionEntity);
                    }
                    await _unitOfWork.SaveChangesAsync();
                }

                return cleanJson;
            }
            catch
            {
                return "[]";
            }
        }

        private string CleanJsonOutput(string rawText)
        {
            if (string.IsNullOrWhiteSpace(rawText)) return "";

            int assistantIndex = rawText.LastIndexOf("<|assistant|>");
            if (assistantIndex != -1)
            {
                rawText = rawText.Substring(assistantIndex + "<|assistant|>".Length);
            }

            rawText = rawText.Trim();

            if (rawText.StartsWith("```json")) rawText = rawText.Substring(7);
            else if (rawText.StartsWith("```")) rawText = rawText.Substring(3);
            if (rawText.EndsWith("```")) rawText = rawText.Substring(0, rawText.Length - 3);

            rawText = rawText.Trim();

            try
            {
                JsonDocument.Parse(rawText);
                return rawText;
            }
            catch
            {
                return "";
            }
        }

        //public async Task<AiProcessingResultDto> ProcessLectureAudioAsync(string audioFullPath)
        //{
        //    if (!File.Exists(audioFullPath))
        //        throw new FileNotFoundException("Audio file not found for AI processing.");

        //    var apiKey = _configuration["AiProvider:ApiKey"];
        //    var baseUrl = _configuration["AiProvider:BaseUrl"] ?? string.Empty;

        //    // تنظيف الـ BaseUrl عشان نضمن إنه ميتلخبطش مع الـ Slash في الدمج اليدوي
        //    baseUrl = baseUrl.TrimEnd('/');

        //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        //    // 1. تحويل ملف الصوت/الفيديو إلى Base64 string
        //    var audioBytes = await File.ReadAllBytesAsync(audioFullPath);
        //    var audioBase64 = Convert.ToBase64String(audioBytes);

        //    // 2. صياغة الـ Prompt والـ Payload بنفس الـ Structure اللي السيرفر مستنيه بالملي
        //    var promptText = "Translate or transcribe this audio accurately. At the very end of the transcription, add a separator '|||SUMMARY|||' followed by a valid JSON array of strings containing the key summary points of the audio.";

        //    var payload = new
        //    {
        //        model_id = "mistral.voxtral-small-24b-2507", // أو أي موديل مالتي ميديا شغال عندكم
        //        messages = new[]
        //        {
        //            new
        //            {
        //                role = "user",
        //                text = promptText,
        //                // السيرفر بيسميها images بناءً على المثال، وبياخد الـ Base64 جواها

        //            }
        //        },
        //        max_tokens = 2000
        //    };

        //    var jsonString = JsonSerializer.Serialize(payload);
        //    var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

        //    // 3. الإرسال للمسار الصحيح بالملي المذكور في مثالك الجديد
        //    var response = await _httpClient.PostAsync($"{baseUrl}/student/multimodal-chat", content);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var errorContent = await response.Content.ReadAsStringAsync();
        //        throw new Exception($"AI Course Provider Error: {response.StatusCode} - {errorContent}");
        //    }

        //    var jsonResponse = await response.Content.ReadAsStringAsync();
        //    using var doc = JsonDocument.Parse(jsonResponse);

        //    // 4. قراءة الرد (تأكد من شكل الـ Response اللي راجع، لو OpenAI format هيكون choices[0].message.content)
        //    string fullText = string.Empty;

        //    if (doc.RootElement.TryGetProperty("choices", out var choices))
        //    {
        //        fullText = choices[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
        //    }
        //    else if (doc.RootElement.TryGetProperty("text", out var textProp))
        //    {
        //        fullText = textProp.GetString() ?? string.Empty;
        //    }

        //    // 5. تفكيك النص المستلم إلى تفريغ وتلخيص
        //    var result = new AiProcessingResultDto();

        //    if (fullText.Contains("|||SUMMARY|||"))
        //    {
        //        var parts = fullText.Split("|||SUMMARY|||");
        //        result.FullTranscript = parts[0].Trim();
        //        result.SummaryPointsJson = parts[1].Trim();
        //    }
        //    else
        //    {
        //        result.FullTranscript = fullText;
        //        result.SummaryPointsJson = "[]";
        //    }

        //    return result;
        //}



        //public async Task<AiProcessingResultDto> ProcessLectureAudioAsync(string audioFullPath)
        //{
        //    if (!File.Exists(audioFullPath))
        //        throw new FileNotFoundException("Audio file not found for AI processing.");

        //    var apiKey = _configuration["AiProvider:ApiKey"];
        //    var baseUrl = _configuration["AiProvider:BaseUrl"] ?? string.Empty;

        //    // 1. القفلة الهندسية لضمان عدم طيران الـ v1 من المسار
        //    if (!baseUrl.EndsWith("/"))
        //    {
        //        baseUrl += "/";
        //    }

        //    _httpClient.BaseAddress = new Uri(baseUrl);
        //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        //    using var requestContent = new MultipartFormDataContent();

        //    // 2. استخدمنا using لضمان تحرير ملف الفيديو/الصوت من الـ Memory فورا بعد الرفع
        //    using var fileStream = new FileStream(audioFullPath, FileMode.Open, FileAccess.Read);
        //    using var fileContent = new StreamContent(fileStream);
        //    fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/mpeg"); // صالحة للـ mp3 والـ mp4

        //    requestContent.Add(fileContent, "file", Path.GetFileName(audioFullPath));
        //    requestContent.Add(new StringContent("mistral.voxtral-small-24b-2507"), "model");

        //    var prompt = "Translate or transcribe this audio accurately. At the very end of the transcription, add a separator '|||SUMMARY|||' followed by a valid JSON array of strings containing the key summary points of the audio.";
        //    //requestContent.Add(new StringContent(prompt, Encoding.UTF8, "application/json"));
        //    requestContent.Add(new StringContent(prompt), "application/json");
        //    //requestContent.Add(new StringContent(prompt), "prompt");

        //    // 3. إرسال الريكويست للمسار الصحيح: /api/v1/audio/transcriptions
        //    var response = await _httpClient.PostAsync("student/audio", requestContent);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var errorContent = await response.Content.ReadAsStringAsync();
        //        throw new Exception($"AI Course Provider Error: {response.StatusCode} - {errorContent}");
        //    }

        //    var jsonResponse = await response.Content.ReadAsStringAsync();
        //    using var doc = JsonDocument.Parse(jsonResponse);

        //    // قراءة النص من الـ Standard Whisper Response
        //    var fullText = doc.RootElement.GetProperty("text").GetString() ?? string.Empty;

        //    var result = new AiProcessingResultDto();

        //    if (fullText.Contains("|||SUMMARY|||"))
        //    {
        //        var parts = fullText.Split("|||SUMMARY|||");
        //        result.FullTranscript = parts[0].Trim();
        //        result.SummaryPointsJson = parts[1].Trim();
        //    }
        //    else
        //    {
        //        result.FullTranscript = fullText;
        //        result.SummaryPointsJson = "[]";
        //    }

        //    return result;
        //}

        //public async Task<AiProcessingResultDto> ProcessLectureAudioAsync(string audioFullPath)
        //{
        //    if (!File.Exists(audioFullPath))
        //        throw new FileNotFoundException("Audio file not found for AI processing.");

        //    // 1. ضغط وتقليص حجم الصوت
        //    string compressedAudioPath = await CompressAudioAsync(audioFullPath);

        //    // تحديد مسار الحفظ داخل الـ wwwroot ليكون متاحاً برابط HTTP
        //    string fileName = $"{Guid.NewGuid()}.mp3";
        //    string tempFolder = Path.Combine(_webHostEnvironment.WebRootPath, "temp-audios");

        //    if (!Directory.Exists(tempFolder))
        //        Directory.CreateDirectory(tempFolder);

        //    string publicFilePath = Path.Combine(tempFolder, fileName);

        //    // نقل الملف المضغوط إلى فولدر الـ wwwroot
        //    File.Copy(compressedAudioPath, publicFilePath, true);

        //    try
        //    {
        //        // 2. توليد رابط الـ HTTP المباشر الخاص بالسيرفر بتاعك
        //        var request = _httpContextAccessor.HttpContext.Request;
        //        // ده هيطلع حاجة زى: https://domain.com/temp-audios/xyz.mp3
        //        string audioUrl = $"{request.Scheme}://{request.Host}/temp-audios/{fileName}";

        //        // 3. إعدادات الـ Gateway والـ HttpClient
        //        var apiKey = _configuration["AiProvider:ApiKey"];
        //        var baseUrl = (_configuration["AiProvider:BaseUrl"] ?? "http://apiaccess.iti.net.eg");

        //        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        //        var promptText = "Translate or transcribe this audio accurately. At the very end of the transcription, add a separator '|||SUMMARY|||' followed by a valid JSON array of strings containing the key summary points of the audio.";

        //        // 4. بناء الـ Payload النظيف باستخدام رابط الـ HTTP بتاع سيرفرك
        //        var payload = new
        //        {
        //            model_id = "amazon.nova-2-multimodal-embeddings-v1:0",
        //            messages = new[]
        //            {
        //                new
        //                {
        //                    role = "user",
        //                    content = new object[]
        //                    {
        //                        // تغيير الـ type هنا إلى audio والـ Key إلى input_audio أو audio_url مباشرة
        //                        new
        //                        {
        //                            type = "audio",
        //                            audio_url = new { url = audioUrl }
        //                        },
        //                        new
        //                        {
        //                            type = "text",
        //                            text = promptText
        //                        }
        //                    }
        //                }
        //            },
        //            temperature = 0.0,
        //            max_tokens = 4096
        //        };

        //        var jsonString = JsonSerializer.Serialize(payload);
        //        var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

        //        // 5. إرسال الريكويست للـ Gateway
        //        var response = await _httpClient.PostAsync($"{baseUrl}student/multimodal-chat", content);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var errorContent = await response.Content.ReadAsStringAsync();
        //            throw new Exception($"AI Gateway Error: {response.StatusCode} - {errorContent}");
        //        }

        //        var jsonResponse = await response.Content.ReadAsStringAsync();
        //        using var doc = JsonDocument.Parse(jsonResponse);

        //        var fullText = doc.RootElement
        //            .GetProperty("choices")[0]
        //            .GetProperty("message")
        //            .GetProperty("content")
        //            .GetString() ?? string.Empty;

        //        var result = new AiProcessingResultDto();

        //        if (fullText.Contains("|||SUMMARY|||"))
        //        {
        //            var parts = fullText.Split("|||SUMMARY|||");
        //            result.FullTranscript = parts[0].Trim();
        //            result.SummaryPointsJson = parts[1].Trim();
        //        }
        //        else
        //        {
        //            result.FullTranscript = fullText;
        //            result.SummaryPointsJson = "[]";
        //        }

        //        return result;
        //    }
        //    finally
        //    {
        //        // 6. التنظيف الفوري للملفات المؤقتة (سواء نجح الريكويست أو فشل)
        //        if (File.Exists(compressedAudioPath) && compressedAudioPath != audioFullPath)
        //        {
        //            try { File.Delete(compressedAudioPath); } catch { }
        //        }

        //        // مسح الملف من الـ wwwroot عشان متمليش الهارد ديسك
        //        if (File.Exists(publicFilePath))
        //        {
        //            try { File.Delete(publicFilePath); } catch { }
        //        }
        //    }
        //}
        //private async Task<string> CompressAudioAsync(string inputFilePath)
        //{
        //    var tempFolder = Path.GetTempPath();
        //    var outputFilePath = Path.Combine(tempFolder, $"{Guid.NewGuid()}.mp3");

        //    // إعدادات ضغط FFmpeg:
        //    // -vn: إلغاء مسار الفيديو تماماً والتركيز على الصوت فقط لتقليص الحجم
        //    // -acodec libmp3lame: استخدام ترميز MP3 القياسي
        //    // -ar 16000: خفض الـ Sample Rate لـ 16 كيلوهرتز (المثالية للتفريغ)
        //    // -ac 1: تحويل قنوات الصوت إلى مونو (قناة واحدة بدلاً من ستيريو) لتقليص الحجم للنصف
        //    // -ab 32k: خفض معدل الترميز لـ 32 كيلوبايت بالثانية (حجم صغير جداً مع وضوح ممتاز للذكاء الاصطناعي)
        //    var arguments = $"-y -i \"{inputFilePath}\" -vn -acodec libmp3lame -ar 16000 -ac 1 -ab 32k \"{outputFilePath}\"";

        //    var startInfo = new ProcessStartInfo
        //    {
        //        FileName = "ffmpeg", // يجب أن يكون FFmpeg مثبتاً على السيرفر أو جهاز التطوير ومضافاً للـ PATH环境变量
        //        Arguments = arguments,
        //        RedirectStandardOutput = true,
        //        RedirectStandardError = true,
        //        UseShellExecute = false,
        //        CreateNoWindow = true
        //    };

        //    try
        //    {
        //        using var process = new Process { StartInfo = startInfo };
        //        process.Start();
        //        await process.WaitForExitAsync();

        //        if (process.ExitCode == 0 && File.Exists(outputFilePath))
        //        {
        //            return outputFilePath;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // في حال عدم توفر FFmpeg على جهاز التطوير، قم بالتراجع واستخدام الملف الأصلي دون ضغط لمنع توقف السيستم
        //        Debug.WriteLine($"FFmpeg compression failed: {ex.Message}. Falling back to original file.");
        //    }

        //    return inputFilePath;
        //}

    }
}

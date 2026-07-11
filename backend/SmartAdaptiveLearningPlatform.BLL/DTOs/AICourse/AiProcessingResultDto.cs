using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AiProcessingResultDto
    {
        public string FullTranscript { get; set; } = string.Empty;
        public List<string> SummaryPointsJson { get; set; }  = [];
    }
}

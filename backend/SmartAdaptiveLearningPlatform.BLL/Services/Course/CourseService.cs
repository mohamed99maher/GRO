using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseService : ICourseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileService _fileService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CourseService(IUnitOfWork unitOfWork , IFileService fileService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _fileService = fileService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GeneralResult<CourseDetailDto>> GetCourseByIdAsync(int courseId, string? userId = null, bool isAdmin = false)
        {
            var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(courseId);
            if (course == null)
                return GeneralResult<CourseDetailDto>.NotFoundResult("Course not found.");

            bool isInstructor = userId is not null && course.InstructorId == userId;
            bool isEnrolled = userId is not null && isAdmin == false && isInstructor == false
                ? await _unitOfWork.EnrollmentRepository.GetEnrollmentByStudentAndCourseAsync(userId, courseId) is not null
                : false;

            bool CanAccessLecture(Lecture lecture) =>
                lecture.IsFreePreview || isAdmin || isInstructor || isEnrolled;

            var freePreviewCount = course.Modules
                .SelectMany(m => m.Lectures)
                .Count(l => l.IsFreePreview);

            bool hasAccess = isAdmin || isInstructor || isEnrolled;

            var dto = new CourseDetailDto
            {
                Id = course.Id,
                Title = course.Title,
                Price = course.Price,
                OriginalPrice = course.OriginalPrice,
                ImageUrl = course.ImageUrl,
                Description = course.Description,
                InstructorName = course.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : "Unknown",
                InstructorTitle = course.Instructor?.InstructorProfile?.CurrentJobTitle,
                CategoryName = course.Category?.Name ?? "Uncategorized",
                Level = course.Level.ToString(),
                Language = course.Language.ToString(),
                TotalDurationInMinutes = course.TotalDurationInMinutes,
                AverageRating = Math.Round(course.AverageRating, 1),
                RatingCount = course.RatingCount,
                ViewCount = course.ViewCount,
                FreePreviewCount = freePreviewCount,
                HasAccess = hasAccess,
                Tags = course.CourseTags?.Select(ct => ct.Tag.Name).OrderBy(n => n).ToList() ?? new(),
                Prerequisites = course.Prerequisites?.OrderBy(p => p.DisplayOrder).Select(p => p.Description).ToList() ?? new(),
                Outcomes = course.Outcomes?.OrderBy(o => o.DisplayOrder).Select(o => o.Description).ToList() ?? new(),
                Modules = course.Modules
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => new ModuleDetailDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        DisplayOrder = m.DisplayOrder,
                        Lectures = m.Lectures
                            .OrderBy(l => l.DisplayOrder)
                            .Select(l => new LectureDetailDto
                            {
                                Id = l.Id,
                                Title = l.Title,
                                VideoUrl = CanAccessLecture(l) ? l.VideoUrl : null,
                                IsFreePreview = l.IsFreePreview,
                                IsLocked = !CanAccessLecture(l),
                                DurationInMinutes = l.DurationInMinutes,
                                DisplayOrder = l.DisplayOrder,
                                Questions = l.Questions
                                    .Select(q => new QuestionDetailDto
                                    {
                                        Id = q.Id,
                                        QuestionText = q.QuestionText,
                                        Options = JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? new(),
                                        Topic = q.Topic
                                    }).ToList()
                            }).ToList()
                    }).ToList()
            };

            return GeneralResult<CourseDetailDto>.SuccessResult(dto);
        }

        public async Task<GeneralResult<PagedResult<CourseResponseDto>>> GetPagedCoursesAsync(CourseFilterParameters parameters)
        {
            Expression<Func<Course, bool>> filter = c =>
                (string.IsNullOrEmpty(parameters.SearchTerm) || c.Title.Contains(parameters.SearchTerm)) &&
                (string.IsNullOrEmpty(parameters.Level) || c.Level.ToString() == parameters.Level) &&
                (string.IsNullOrEmpty(parameters.Language) || c.Language.ToString() == parameters.Language) &&
                (!parameters.HasSubtitles.HasValue || c.HasSubtitles == parameters.HasSubtitles.Value) &&
                (!parameters.MinDuration.HasValue || c.TotalDurationInMinutes >= parameters.MinDuration.Value) &&
                (!parameters.MaxDuration.HasValue || c.TotalDurationInMinutes <= parameters.MaxDuration.Value) &&
                (!parameters.MinRating.HasValue || c.AverageRating >= parameters.MinRating.Value) &&
                (!parameters.CategoryId.HasValue || c.CategoryId == parameters.CategoryId.Value) &&
                (parameters.IncludeUnpublished == true || (!c.Draft && c.IsPublished));

            Func<IQueryable<Course>, IOrderedQueryable<Course>> orderByExpression = q => q.OrderByDescending(c => c.CreatedAt);

            if (!string.IsNullOrEmpty(parameters.OrderBy))
            {
                orderByExpression = parameters.OrderBy.ToLower() switch
                {
                    "priceasc" => q => q.OrderBy(c => c.Price),
                    "pricedesc" => q => q.OrderByDescending(c => c.Price),
                    "newest" => q => q.OrderByDescending(c => c.CreatedAt),
                    "ratingdesc" => q => q.OrderByDescending(c => c.AverageRating), 
                    _ => q => q.OrderByDescending(c => c.CreatedAt)
                };
            }

            var (items, totalCount) = await _unitOfWork.Courses.GetPagedAsync(
                filter: filter,
                orderBy: orderByExpression,
                includeProperties: "Category,Instructor,Instructor.InstructorProfile,CourseTags.Tag",    
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize
            );

            var courseDtos = items.Select(c => new CourseResponseDto
            {
                Id = c.Id,
                Title = c.Title,
                Price = c.Price,
                OriginalPrice = c.OriginalPrice,
                InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : "Unknown",
                InstructorTitle = c.Instructor?.InstructorProfile?.CurrentJobTitle,
                CategoryName = c.Category?.Name ?? "Uncategorized",
                ImageUrl = c.ImageUrl ?? "",
                Description = c.Description,
                CreatedAt = c.CreatedAt,
                Level = c.Level.ToString(),
                Language = c.Language.ToString(),
                TotalDurationInMinutes = c.TotalDurationInMinutes,
                AverageRating = Math.Round(c.AverageRating, 1), 
                RatingCount = c.RatingCount,
                Tags = c.CourseTags?.Select(ct => ct.Tag.Name).OrderBy(n => n).ToList() ?? new()
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);
            var metadata = new PaginationMetadata
            {
                CurrentPage = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = parameters.PageNumber < totalPages,
                HasPrevious = parameters.PageNumber > 1
            };

            var pagedResult = new PagedResult<CourseResponseDto> { Items = courseDtos, Metadata = metadata };

            return GeneralResult<PagedResult<CourseResponseDto>>.SuccessResult(pagedResult);
        }

        public async Task<GeneralResult<bool>> CreateCourseAsync(CreateCourseDto dto, string instructorId)
        {
            var categoryExists = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (categoryExists == null) return GeneralResult<bool>.FailResult("The selected category does not exist.");

            var course = new Course
            {
                CouponCode = dto.CouponCode,
                Discount =dto.Discount,
                MaxUses = dto.MaxUses,
                Title = dto.Title,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                InstructorId = instructorId, 
                HasSubtitles = dto.HasSubtitles,
                ImageUrl = dto.ImageUrl,
                Description = dto.Description,
                TotalDurationInMinutes = 0,
                CreatedAt = DateTime.UtcNow,
                Level = Enum.TryParse<CourseLevel>(dto.Level, true, out var parsedLevel)
                        ? parsedLevel
                        : CourseLevel.AllLevels,
                Language = Enum.TryParse<CourseLanguage>(dto.Language, true, out var parsedLang)
                        ? parsedLang
                        : CourseLanguage.Arabic
            };

            if (dto.Tags.Count != 0)
            {
                var tagNames = dto.Tags.Select(t => t.Trim()).Distinct().ToList();
                var existingTags = await _unitOfWork.Tags.GetAllGenericAsync(t => tagNames.Contains(t.Name));
                var existingTagNames = existingTags.Select(t => t.Name).ToHashSet();

                foreach (var name in tagNames)
                {
                    Tag tag;
                    if (existingTagNames.Contains(name))
                    {
                        tag = existingTags.First(t => t.Name == name);
                    }
                    else
                    {
                        tag = new Tag { Name = name };
                        _unitOfWork.Tags.Create(tag);
                    }
                    course.CourseTags.Add(new CourseTag { Tag = tag });
                }
            }

            for (int i = 0; i < dto.Prerequisites.Count; i++)
            {
                course.Prerequisites.Add(new CoursePrerequisite
                {
                    Description = dto.Prerequisites[i].Trim(),
                    DisplayOrder = i + 1
                });
            }

            for (int i = 0; i < dto.Outcomes.Count; i++)
            {
                course.Outcomes.Add(new CourseOutcome
                {
                    Description = dto.Outcomes[i].Trim(),
                    DisplayOrder = i + 1
                });
            }

            _unitOfWork.Courses.Create(course);
            var rowsAffected = await _unitOfWork.SaveChangesAsync();

            return rowsAffected > 0
                ? GeneralResult<bool>.SuccessResult(true, "Course created successfully.")
                : GeneralResult<bool>.FailResult("An error occurred while saving the course.");
        }

        public async Task<GeneralResult<bool>> UpdateCourseAsync(int courseId, UpdateCourseDto dto, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
            {
                return GeneralResult<bool>.NotFoundResult("Course not found.");
            }

            
            if (course.ImageUrl != dto.ImageUrl)
            {
                if (!string.IsNullOrEmpty(course.ImageUrl))
                {
                    _fileService.DeleteFile(course.ImageUrl);
                }

                course.ImageUrl = dto.ImageUrl;
            }

            course.Title = dto.Title;
            course.Price = dto.Price;
            course.CategoryId = dto.CategoryId;
            course.HasSubtitles = dto.HasSubtitles;
            course.Description = dto.Description;
            course.Level = Enum.TryParse<CourseLevel>(dto.Level, true, out var parsedLevel)
                        ? parsedLevel
                        : CourseLevel.AllLevels;
            course.Language = Enum.TryParse<CourseLanguage>(dto.Language, true, out var parsedLang)
                        ? parsedLang
                        : CourseLanguage.Arabic;
            course.CouponCode = dto.CouponCode;
            course.Discount = dto.Discount;
            course.MaxUses = dto.MaxUses;
            course.IsFree = dto.IsFree;
            course.Draft = dto.Draft;
            course.IsPublished = dto.IsPublished;
            course.PreviewVideoUrl = dto.PreviewVideoUrl;
            course.ReviewStatus = dto.ReviewStatus;

            // Re-sync Tags
            var existingCourseTags = await _unitOfWork.CourseTagsRepo
                .GetAllGenericAsync(ct => ct.CourseId == courseId, trackChanges: true);
            foreach (var ct in existingCourseTags)
                _unitOfWork.CourseTagsRepo.Delete(ct);

            if (dto.Tags.Count != 0)
            {
                var tagNames = dto.Tags.Select(t => t.Trim()).Distinct().ToList();
                var existingTags = await _unitOfWork.Tags.GetAllGenericAsync(t => tagNames.Contains(t.Name));
                var existingTagNames = existingTags.Select(t => t.Name).ToHashSet();

                foreach (var name in tagNames)
                {
                    Tag tag;
                    if (existingTagNames.Contains(name))
                    {
                        tag = existingTags.First(t => t.Name == name);
                    }
                    else
                    {
                        tag = new Tag { Name = name };
                        _unitOfWork.Tags.Create(tag);
                    }
                    _unitOfWork.CourseTagsRepo.Create(new CourseTag { CourseId = courseId, Tag = tag });
                }
            }

            // Re-sync Prerequisites
            var existingPrereqs = await _unitOfWork.CoursePrerequisitesRepo
                .GetAllGenericAsync(p => p.CourseId == courseId, trackChanges: true);
            foreach (var p in existingPrereqs)
                _unitOfWork.CoursePrerequisitesRepo.Delete(p);

            for (int i = 0; i < dto.Prerequisites.Count; i++)
            {
                _unitOfWork.CoursePrerequisitesRepo.Create(new CoursePrerequisite
                {
                    CourseId = courseId,
                    Description = dto.Prerequisites[i].Trim(),
                    DisplayOrder = i + 1
                });
            }

            // Re-sync Outcomes
            var existingOutcomes = await _unitOfWork.CourseOutcomesRepo
                .GetAllGenericAsync(o => o.CourseId == courseId, trackChanges: true);
            foreach (var o in existingOutcomes)
                _unitOfWork.CourseOutcomesRepo.Delete(o);

            for (int i = 0; i < dto.Outcomes.Count; i++)
            {
                _unitOfWork.CourseOutcomesRepo.Create(new CourseOutcome
                {
                    CourseId = courseId,
                    Description = dto.Outcomes[i].Trim(),
                    DisplayOrder = i + 1
                });
            }

            _unitOfWork.Courses.Update(course);
            var affectedRows = await _unitOfWork.SaveChangesAsync();

            if (affectedRows > 0)
                return GeneralResult<bool>.SuccessResult(true, "Course updated successfully.");

            return GeneralResult<bool>.FailResult("No changes were saved to the database.");
        }

        public async Task<GeneralResult<bool>> DeleteCourseAsync(int courseId, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
            {
                return GeneralResult<bool>.NotFoundResult("Course not found.");
            }

            if (!string.IsNullOrEmpty(course.ImageUrl))
            {
                _fileService.DeleteFile(course.ImageUrl);
            }

            _unitOfWork.Courses.Delete(course); 
            var affectedRows = await _unitOfWork.SaveChangesAsync();

            if (affectedRows > 0)
                return GeneralResult<bool>.SuccessResult(true, "Course and its associated image were deleted successfully.");

            return GeneralResult<bool>.FailResult("Failed to delete the course from the database.");
        }

        public async Task<GeneralResult<bool>> AddTagsToCourseAsync(int courseId, AddTagsToCourseDto dto, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<bool>.NotFoundResult("Course not found.");

            var tagNames = dto.TagNames.Select(t => t.Trim()).Distinct().ToList();
            var existingTags = await _unitOfWork.Tags.GetAllGenericAsync(t => tagNames.Contains(t.Name));
            var existingTagNames = existingTags.Select(t => t.Name).ToHashSet();
            var existingCourseTags = await _unitOfWork.CourseTagsRepo
                .GetAllGenericAsync(ct => ct.CourseId == courseId);
            var existingCourseTagIds = existingCourseTags.Select(ct => ct.TagId).ToHashSet();

            foreach (var name in tagNames)
            {
                Tag tag;
                if (existingTagNames.Contains(name))
                {
                    tag = existingTags.First(t => t.Name == name);
                }
                else
                {
                    tag = new Tag { Name = name };
                    _unitOfWork.Tags.Create(tag);
                }

                if (!existingCourseTagIds.Contains(tag.Id))
                {
                    _unitOfWork.CourseTagsRepo.Create(new CourseTag { CourseId = courseId, Tag = tag });
                }
            }

            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Tags added successfully.")
                : GeneralResult<bool>.SuccessResult(true, "Tags already exist on this course.");
        }

        public async Task<GeneralResult<bool>> RemoveTagFromCourseAsync(int courseId, int tagId, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var courseTag = await _unitOfWork.CourseTagsRepo
                .FirstOrDefaultAsync(ct => ct.CourseId == courseId && ct.TagId == tagId, trackChanges: true);
            if (courseTag == null)
                return GeneralResult<bool>.FailResult("Tag not found on this course.");

            _unitOfWork.CourseTagsRepo.Delete(courseTag);
            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Tag removed from course.")
                : GeneralResult<bool>.FailResult("Failed to remove tag.");
        }

        public async Task<GeneralResult<bool>> AddPrerequisitesAsync(int courseId, PrerequisiteListDto dto, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<bool>.NotFoundResult("Course not found.");

            var existingPrereqs = await _unitOfWork.CoursePrerequisitesRepo
                .GetAllGenericAsync(p => p.CourseId == courseId);
            var maxOrder = existingPrereqs.Any() ? existingPrereqs.Max(p => p.DisplayOrder) : 0;

            for (int i = 0; i < dto.Descriptions.Count; i++)
            {
                var prereq = new CoursePrerequisite
                {
                    CourseId = courseId,
                    Description = dto.Descriptions[i].Trim(),
                    DisplayOrder = maxOrder + i + 1
                };
                _unitOfWork.CoursePrerequisitesRepo.Create(prereq);
            }

            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Prerequisites added successfully.")
                : GeneralResult<bool>.FailResult("Failed to add prerequisites.");
        }

        public async Task<GeneralResult<bool>> UpdatePrerequisiteAsync(int prerequisiteId, PrerequisiteDto dto, string userId, bool isAdmin)
        {
            var prereq = await _unitOfWork.CoursePrerequisitesRepo
                .FirstOrDefaultAsync(p => p.Id == prerequisiteId, trackChanges: true);
            if (prereq == null)
                return GeneralResult<bool>.NotFoundResult("Prerequisite not found.");

            var ownership = await CheckCourseOwnershipAsync(prereq.CourseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            prereq.Description = dto.Description.Trim();
            _unitOfWork.CoursePrerequisitesRepo.Update(prereq);
            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Prerequisite updated.")
                : GeneralResult<bool>.FailResult("No changes saved.");
        }

        public async Task<GeneralResult<bool>> RemovePrerequisiteAsync(int prerequisiteId, string userId, bool isAdmin)
        {
            var prereq = await _unitOfWork.CoursePrerequisitesRepo
                .FirstOrDefaultAsync(p => p.Id == prerequisiteId, trackChanges: true);
            if (prereq == null)
                return GeneralResult<bool>.NotFoundResult("Prerequisite not found.");

            var ownership = await CheckCourseOwnershipAsync(prereq.CourseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            _unitOfWork.CoursePrerequisitesRepo.Delete(prereq);
            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Prerequisite removed.")
                : GeneralResult<bool>.FailResult("Failed to remove prerequisite.");
        }

        public async Task<GeneralResult<bool>> AddOutcomesAsync(int courseId, OutcomeListDto dto, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<bool>.NotFoundResult("Course not found.");

            var existingOutcomes = await _unitOfWork.CourseOutcomesRepo
                .GetAllGenericAsync(o => o.CourseId == courseId);
            var maxOrder = existingOutcomes.Any() ? existingOutcomes.Max(o => o.DisplayOrder) : 0;

            for (int i = 0; i < dto.Descriptions.Count; i++)
            {
                var outcome = new CourseOutcome
                {
                    CourseId = courseId,
                    Description = dto.Descriptions[i].Trim(),
                    DisplayOrder = maxOrder + i + 1
                };
                _unitOfWork.CourseOutcomesRepo.Create(outcome);
            }

            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Outcomes added successfully.")
                : GeneralResult<bool>.FailResult("Failed to add outcomes.");
        }

        public async Task<GeneralResult<bool>> UpdateOutcomeAsync(int outcomeId, OutcomeDto dto, string userId, bool isAdmin)
        {
            var outcome = await _unitOfWork.CourseOutcomesRepo
                .FirstOrDefaultAsync(o => o.Id == outcomeId, trackChanges: true);
            if (outcome == null)
                return GeneralResult<bool>.NotFoundResult("Outcome not found.");

            var ownership = await CheckCourseOwnershipAsync(outcome.CourseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            outcome.Description = dto.Description.Trim();
            _unitOfWork.CourseOutcomesRepo.Update(outcome);
            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Outcome updated.")
                : GeneralResult<bool>.FailResult("No changes saved.");
        }

        public async Task<GeneralResult<bool>> RemoveOutcomeAsync(int outcomeId, string userId, bool isAdmin)
        {
            var outcome = await _unitOfWork.CourseOutcomesRepo
                .FirstOrDefaultAsync(o => o.Id == outcomeId, trackChanges: true);
            if (outcome == null)
                return GeneralResult<bool>.NotFoundResult("Outcome not found.");

            var ownership = await CheckCourseOwnershipAsync(outcome.CourseId, userId, isAdmin);
            if (!ownership.Success)
                return ownership;

            _unitOfWork.CourseOutcomesRepo.Delete(outcome);
            var affectedRows = await _unitOfWork.SaveChangesAsync();
            return affectedRows > 0
                ? GeneralResult<bool>.SuccessResult(true, "Outcome removed.")
                : GeneralResult<bool>.FailResult("Failed to remove outcome.");
        }

        public async Task<GeneralResult<List<TagDto>>> GetAllTagsAsync()
        {
            var tags = await _unitOfWork.Tags.GetAllAsync();
            var tagDtos = tags.Select(t => new TagDto { Id = t.Id, Name = t.Name }).ToList();
            return GeneralResult<List<TagDto>>.SuccessResult(tagDtos);
        }

        public async Task<GeneralResult<CourseRatingDistributionDto>> GetCourseRatingDistributionAsync(int courseId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<CourseRatingDistributionDto>.NotFoundResult("Course not found.");

            var ratings = await _unitOfWork.CourseRating.GetAllGenericAsync(r => r.CourseId == courseId);

            var distribution = new CourseRatingDistributionDto
            {
                OneStar = ratings.Count(r => r.Stars == 1),
                TwoStars = ratings.Count(r => r.Stars == 2),
                ThreeStars = ratings.Count(r => r.Stars == 3),
                FourStars = ratings.Count(r => r.Stars == 4),
                FiveStars = ratings.Count(r => r.Stars == 5)
            };

            return GeneralResult<CourseRatingDistributionDto>.SuccessResult(distribution);
        }

        public async Task<GeneralResult<CourseRatingsResultDto>> GetCourseRatingsAsync(int courseId, PaginationParameters parameters)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<CourseRatingsResultDto>.NotFoundResult("Course not found.");

            var allRatings = await _unitOfWork.CourseRating.GetAllGenericAsync(r => r.CourseId == courseId);

            var distribution = new CourseRatingDistributionDto
            {
                OneStar = allRatings.Count(r => r.Stars == 1),
                TwoStars = allRatings.Count(r => r.Stars == 2),
                ThreeStars = allRatings.Count(r => r.Stars == 3),
                FourStars = allRatings.Count(r => r.Stars == 4),
                FiveStars = allRatings.Count(r => r.Stars == 5)
            };

            var (items, totalCount) = await _unitOfWork.CourseRating.GetPagedAsync(
                filter: r => r.CourseId == courseId,
                orderBy: q => q.OrderByDescending(r => r.CreatedAt),
                includeProperties: "Student",
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize
            );

            var ratingDtos = items.Select(r => new CourseRatingResponseDto
            {
                Id = r.Id,
                Stars = r.Stars,
                ReviewComment = r.ReviewComment,
                StudentName = $"{r.Student.FirstName} {r.Student.LastName}",
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);
            var metadata = new PaginationMetadata
            {
                CurrentPage = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = parameters.PageNumber < totalPages,
                HasPrevious = parameters.PageNumber > 1
            };

            var result = new CourseRatingsResultDto
            {
                Distribution = distribution,
                Ratings = new PagedResult<CourseRatingResponseDto>
                {
                    Items = ratingDtos,
                    Metadata = metadata
                }
            };

            return GeneralResult<CourseRatingsResultDto>.SuccessResult(result);
        }

        public async Task<GeneralResult<bool>> UpdateRatingAsync(int ratingId, UpdateCourseRatingDto dto)
        {
            var rating = await _unitOfWork.CourseRating.FirstOrDefaultAsync(r => r.Id == ratingId, trackChanges: true);
            if (rating == null)
                return GeneralResult<bool>.FailResult("Rating not found.");

            rating.Stars = dto.Stars;
            rating.ReviewComment = dto.ReviewComment;
            rating.UpdatedAt = DateTime.UtcNow;

            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == rating.CourseId, trackChanges: true);

            if (course == null)
            {
                await _unitOfWork.SaveChangesAsync();
                return GeneralResult<bool>.SuccessResult(true, "Rating updated successfully.");
            }

            var existingRatings = (await _unitOfWork.CourseRating.GetAllGenericAsync(r => r.CourseId == rating.CourseId)).ToList();

            var oldEntry = existingRatings.FirstOrDefault(r => r.Id == rating.Id);
            if (oldEntry != null)
                existingRatings.Remove(oldEntry);
            existingRatings.Add(new CourseRating { Stars = dto.Stars });

            course.RatingCount = existingRatings.Count;
            course.AverageRating = existingRatings.Count > 0
                ? (decimal)existingRatings.Average(r => r.Stars)
                : 0;

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<bool>.SuccessResult(true, "Rating updated successfully.");
        }

        private async Task<GeneralResult<bool>> CheckCourseOwnershipAsync(int courseId, string userId, bool isAdmin)
        {
            if (isAdmin)
                return GeneralResult<bool>.SuccessResult(true);

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<bool>.NotFoundResult("Course not found.");

            if (course.InstructorId != userId)
                return GeneralResult<bool>.ForbiddenResult("You do not have permission to modify this course.");

            return GeneralResult<bool>.SuccessResult(true);
        }

        public async Task<GeneralResult<bool>> AddOrUpdateRatingAsync(string studentId, CourseRatingRequestDto ratingDto)
        {
            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == ratingDto.CourseId, trackChanges: true);
            if (course == null)
                return GeneralResult<bool>.FailResult("Course not found.");

            var existingRating = await _unitOfWork.CourseRating.FirstOrDefaultAsync(
                r => r.CourseId == ratingDto.CourseId && r.StudentId == studentId,
                trackChanges: true
            );

            if (existingRating != null)
            {
                existingRating.Stars = ratingDto.Stars;
                existingRating.ReviewComment = ratingDto.ReviewComment;
                existingRating.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                _unitOfWork.CourseRating.Create(new CourseRating
                {
                    CourseId = ratingDto.CourseId,
                    StudentId = studentId,
                    Stars = ratingDto.Stars,
                    ReviewComment = ratingDto.ReviewComment,
                    CreatedAt = DateTime.UtcNow
                });
            }

            var existingRatings = (await _unitOfWork.CourseRating.GetAllGenericAsync(r => r.CourseId == ratingDto.CourseId)).ToList();

            if (existingRating != null)
            {
                var oldEntry = existingRatings.FirstOrDefault(r => r.Id == existingRating.Id);
                if (oldEntry != null)
                    existingRatings.Remove(oldEntry);
                existingRatings.Add(new CourseRating { Stars = ratingDto.Stars });
            }
            else
            {
                existingRatings.Add(new CourseRating { Stars = ratingDto.Stars });
            }

            course.RatingCount = existingRatings.Count;
            course.AverageRating = existingRatings.Count > 0
                ? (decimal)existingRatings.Average(r => r.Stars)
                : 0;

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<bool>.SuccessResult(true, "Course was Rated and statistics updated successfully.");
        }

        // draft course
        public async Task<GeneralResult<CreateDraftCourseResponseDto>>
            CreateDraftCourseAsync(CreateDraftCourseDto dto)
        {
            var instructorId = _httpContextAccessor.HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(instructorId))
                return GeneralResult<CreateDraftCourseResponseDto>
                    .FailResult("Instructor not found.");

            var course = new Course
            {
                Title = dto.Title.Trim(),

                InstructorId = instructorId,

                Draft = true,

                IsPublished = false,

                ReviewStatus = CourseReviewStatus.None,

                PreviewVideoUrl = null
            };

            _unitOfWork.Courses.Create(course);

            var result = await _unitOfWork.SaveChangesAsync();

            if (result <= 0)
            {
                return GeneralResult<CreateDraftCourseResponseDto>
                    .FailResult("Failed to create draft course.");
            }

            return GeneralResult<CreateDraftCourseResponseDto>.SuccessResult(
                new CreateDraftCourseResponseDto
                {
                    CourseId = course.Id
                },
                "Draft course created successfully."
            );
        }

        public async Task<GeneralResult<CourseReviewStatusDto>> SubmitForReviewAsync(int courseId, string userId, bool isAdmin)
        {
            var ownership = await CheckCourseOwnershipAsync(courseId, userId, isAdmin);
            if (!ownership.Success)
                return GeneralResult<CourseReviewStatusDto>.FailResult(ownership.Message);

            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == courseId, trackChanges: true);
            if (course == null)
                return GeneralResult<CourseReviewStatusDto>.NotFoundResult("Course not found.");

            if (course.ReviewStatus == CourseReviewStatus.Pending)
                return GeneralResult<CourseReviewStatusDto>.FailResult("Course is already pending review.");

            if (course.ReviewStatus == CourseReviewStatus.Approved)
                return GeneralResult<CourseReviewStatusDto>.FailResult("Course is already approved and published.");

            course.Draft = false;
            course.ReviewStatus = CourseReviewStatus.Pending;
            course.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<CourseReviewStatusDto>.SuccessResult(MapToReviewStatusDto(course), "Course submitted for review.");
        }

        public async Task<GeneralResult<CourseReviewStatusDto>> GetCourseReviewStatusAsync(int courseId, string userId, bool isAdmin)
        {
            if (!isAdmin)
            {
                var ownership = await CheckCourseOwnershipAsync(courseId, userId, false);
                if (!ownership.Success)
                    return GeneralResult<CourseReviewStatusDto>.FailResult(ownership.Message);
            }

            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<CourseReviewStatusDto>.NotFoundResult("Course not found.");

            return GeneralResult<CourseReviewStatusDto>.SuccessResult(MapToReviewStatusDto(course));
        }

        public async Task<GeneralResult<PagedResult<PendingCourseReviewDto>>> GetPendingReviewCoursesAsync(PaginationParameters pagination)
        {
            var (items, totalCount) = await _unitOfWork.Courses.GetPagedAsync(
                filter: c => c.ReviewStatus == CourseReviewStatus.Pending,
                orderBy: q => q.OrderBy(c => c.UpdatedAt ?? c.CreatedAt),
                includeProperties: "Instructor",
                pageNumber: pagination.PageNumber,
                pageSize: pagination.PageSize
            );

            var dtos = items.Select(c => new PendingCourseReviewDto
            {
                CourseId = c.Id,
                Title = c.Title,
                InstructorId = c.InstructorId,
                InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : "Unknown",
                SubmittedAt = c.UpdatedAt ?? c.CreatedAt
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);
            var metadata = new PaginationMetadata
            {
                CurrentPage = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = pagination.PageNumber < totalPages,
                HasPrevious = pagination.PageNumber > 1
            };

            var pagedResult = new PagedResult<PendingCourseReviewDto> { Items = dtos, Metadata = metadata };
            return GeneralResult<PagedResult<PendingCourseReviewDto>>.SuccessResult(pagedResult);
        }

        public async Task<GeneralResult<CourseReviewStatusDto>> ReviewCourseAsync(int courseId, CourseReviewDecisionDto decision)
        {
            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == courseId, trackChanges: true);
            if (course == null)
                return GeneralResult<CourseReviewStatusDto>.NotFoundResult("Course not found.");

            if (course.ReviewStatus != CourseReviewStatus.Pending)
                return GeneralResult<CourseReviewStatusDto>.FailResult("Course is not pending review.");

            if (decision.Approved)
            {
                course.ReviewStatus = CourseReviewStatus.Approved;
                course.IsPublished = true;
                course.AdminNotes = null;
            }
            else
            {
                course.ReviewStatus = CourseReviewStatus.Rejected;
                course.AdminNotes = decision.AdminNotes;
            }

            course.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            var message = decision.Approved ? "Course approved and published." : "Course rejected.";
            return GeneralResult<CourseReviewStatusDto>.SuccessResult(MapToReviewStatusDto(course), message);
        }

        public async Task<GeneralResult<List<InstructorCourseListItemDto>>> GetInstructorCoursesAsync(string instructorId, string? statusFilter = null)
        {
            Expression<Func<Course, bool>> filter = c => c.InstructorId == instructorId;

            if (!string.IsNullOrEmpty(statusFilter) && statusFilter.ToLower() != "all")
            {
                filter = statusFilter.ToLower() switch
                {
                    "draft" => c => c.InstructorId == instructorId && c.Draft,
                    "pending" => c => c.InstructorId == instructorId && c.ReviewStatus == CourseReviewStatus.Pending,
                    "rejected" => c => c.InstructorId == instructorId && c.ReviewStatus == CourseReviewStatus.Rejected,
                    "approved" => c => c.InstructorId == instructorId && c.ReviewStatus == CourseReviewStatus.Approved,
                    _ => c => c.InstructorId == instructorId
                };
            }

            var courses = await _unitOfWork.Courses
                .GetAllGenericAsync(filter: filter, trackChanges: false);

            var dtos = courses.Select(c => new InstructorCourseListItemDto
            {
                Id = c.Id,
                Title = c.Title,
                ImageUrl = c.ImageUrl,
                Price = c.Price,
                Level = c.Level.ToString(),
                Language = c.Language.ToString(),
                Draft = c.Draft,
                IsPublished = c.IsPublished,
                ReviewStatus = c.ReviewStatus.ToString(),
                AdminNotes = c.AdminNotes,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            }).OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt).ToList();

            return GeneralResult<List<InstructorCourseListItemDto>>.SuccessResult(dtos);
        }

        public async Task<GeneralResult<PagedResult<AdminCourseListItemDto>>> GetAdminCoursesAsync(AdminCourseFilterParams parameters)
        {
            var search = parameters.SearchTerm?.ToLower() ?? "";
            var statusFilter = parameters.Status?.ToLower() ?? "";
            var categoryFilter = parameters.Category ?? "";

            Expression<Func<Course, bool>> filter = c =>
                (string.IsNullOrEmpty(search) || c.Title.ToLower().Contains(search)) &&
                (string.IsNullOrEmpty(statusFilter) || statusFilter == "all" ||
                    (statusFilter == "in review" && c.ReviewStatus == CourseReviewStatus.Pending) ||
                    (statusFilter == "approve" && c.ReviewStatus == CourseReviewStatus.Approved) ||
                    (statusFilter == "reject" && c.ReviewStatus == CourseReviewStatus.Rejected)) &&
                (string.IsNullOrEmpty(categoryFilter) || categoryFilter == "all" || (c.Category != null && c.Category.Name == categoryFilter));

            var isDesc = parameters.SortDir?.ToLower() != "asc";
            Func<IQueryable<Course>, IOrderedQueryable<Course>> orderBy = q =>
                isDesc ? q.OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt) : q.OrderBy(c => c.UpdatedAt ?? c.CreatedAt);

            var (items, totalCount) = await _unitOfWork.Courses.GetPagedAsync(
                filter: filter,
                orderBy: orderBy,
                includeProperties: "Instructor,Category",
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize
            );

            var dtos = items.Select(c =>
            {
                var status = c.ReviewStatus switch
                {
                    CourseReviewStatus.Pending => "In Review",
                    CourseReviewStatus.Approved => "Approve",
                    CourseReviewStatus.Rejected => "Reject",
                    _ => "None"
                };

                return new AdminCourseListItemDto
                {
                    Id = c.Id,
                    InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : "Unknown",
                    InstructorEmail = c.Instructor?.Email ?? "",
                    CourseName = c.Title,
                    Date = (c.UpdatedAt ?? c.CreatedAt).ToString("MMM dd, yyyy"),
                    Category = c.Category?.Name ?? "",
                    Status = status,
                    AvatarUrl = c.Instructor?.ProfilePictureUrl
                };
            }).ToList();

            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);
            var metadata = new PaginationMetadata
            {
                CurrentPage = parameters.PageNumber,
                PageSize = parameters.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = parameters.PageNumber < totalPages,
                HasPrevious = parameters.PageNumber > 1
            };

            var result = new PagedResult<AdminCourseListItemDto> { Items = dtos, Metadata = metadata };
            return GeneralResult<PagedResult<AdminCourseListItemDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<AdminCourseDetailDto>> GetAdminCourseDetailAsync(int courseId)
        {
            var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(courseId);
            if (course == null)
                return GeneralResult<AdminCourseDetailDto>.NotFoundResult("Course not found.");

            var status = course.ReviewStatus switch
            {
                CourseReviewStatus.Pending => "In Review",
                CourseReviewStatus.Approved => "Approve",
                CourseReviewStatus.Rejected => "Reject",
                _ => "None"
            };

            var dto = new AdminCourseDetailDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description ?? "",
                Price = course.Price,
                OriginalPrice = course.OriginalPrice,
                ImageUrl = course.ImageUrl,
                CategoryName = course.Category?.Name ?? "Uncategorized",
                Status = status,
                Level = course.Level.ToString(),
                Language = course.Language.ToString(),
                TotalDurationInMinutes = course.TotalDurationInMinutes,
                AverageRating = Math.Round(course.AverageRating, 1),
                InstructorName = course.Instructor != null ? $"{course.Instructor.FirstName} {course.Instructor.LastName}" : "Unknown",
                InstructorEmail = course.Instructor?.Email ?? "",
                InstructorAvatarUrl = course.Instructor?.ProfilePictureUrl,
                InstructorTitle = course.Instructor?.InstructorProfile?.CurrentJobTitle,
                Outcomes = course.Outcomes?.OrderBy(o => o.DisplayOrder).Select(o => o.Description).ToList() ?? new(),
                Prerequisites = course.Prerequisites?.OrderBy(p => p.DisplayOrder).Select(p => p.Description).ToList() ?? new(),
                Skills = course.CourseTags?.Select(ct => ct.Tag.Name).OrderBy(n => n).ToList() ?? new(),
                Modules = course.Modules
                    .OrderBy(m => m.DisplayOrder)
                    .Select(m => new AdminModuleDetailDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        DisplayOrder = m.DisplayOrder,
                        Lectures = m.Lectures
                            .OrderBy(l => l.DisplayOrder)
                            .Select(l => new AdminLectureDetailDto
                            {
                                Id = l.Id,
                                Title = l.Title,
                                DurationInMinutes = l.DurationInMinutes,
                                VideoUrl = l.VideoUrl,
                                IsFreePreview = l.IsFreePreview,
                                DisplayOrder = l.DisplayOrder
                            }).ToList()
                    }).ToList()
            };

            return GeneralResult<AdminCourseDetailDto>.SuccessResult(dto);
        }

        public async Task<GeneralResult> UpdateCourseStatusAsync(int courseId, UpdateCourseStatusDto dto)
        {
            var course = await _unitOfWork.Courses.FirstOrDefaultAsync(c => c.Id == courseId, trackChanges: true);
            if (course == null)
                return GeneralResult.NotFoundResult("Course not found.");

            var newStatus = dto.Status.ToLower() switch
            {
                "in review" => CourseReviewStatus.Pending,
                "approve" => CourseReviewStatus.Approved,
                "reject" => CourseReviewStatus.Rejected,
                _ => (CourseReviewStatus?)null
            };

            if (newStatus == null)
                return GeneralResult.FailResult("Invalid status.");

            course.ReviewStatus = newStatus.Value;
            if (newStatus == CourseReviewStatus.Approved)
                course.IsPublished = true;

            course.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Course status updated.");
        }

        private static CourseReviewStatusDto MapToReviewStatusDto(Course course)
        {
            return new CourseReviewStatusDto
            {
                CourseId = course.Id,
                Title = course.Title,
                PreviewVideoUrl = course.PreviewVideoUrl,
                Draft = course.Draft,
                IsPublished = course.IsPublished,
                ReviewStatus = course.ReviewStatus.ToString(),
                AdminNotes = course.AdminNotes
            };
        }

        public async Task<GeneralResult<InstructorCourseEditDto>> GetInstructorCourseForEditAsync(int courseId, string instructorId)
        {
            var course = await _unitOfWork.Courses
                .GetInstructorCourseForEditAsync(courseId, instructorId);

            if (course == null)
                return GeneralResult<InstructorCourseEditDto>
                    .FailResult("Course not found");

            var dto = new InstructorCourseEditDto
            {
                Id = course.Id,
                Title = course.Title,
                Price = course.Price,
                IsFree = course.IsFree,
                Description = course.Description,

                Tags = course.CourseTags
                    .Select(x => x.Tag.Name)
                    .ToList(),

                Prerequisites = course.Prerequisites
                    .Select(x => x.Description)
                    .ToList(),

                Outcomes = course.Outcomes
                    .Select(x => x.Description)
                    .ToList()
            };

            return GeneralResult<InstructorCourseEditDto>
                .SuccessResult(dto);
        }

        public async Task<GeneralResult<InstructorMyCoursesResponseDto>> GetMyCoursesAsync(string instructorId)
        {
            var courses = await _unitOfWork.Courses.GetInstructorCoursesAsync(instructorId);

            var response = new InstructorMyCoursesResponseDto
            {
                PublishedCount = courses.Count(c => c.IsPublished),

                DraftCount = courses.Count(c => c.Draft),

                UnderReviewCount = courses.Count(c =>
                    c.ReviewStatus == CourseReviewStatus.Pending),

                ArchivedCount = courses.Count(c =>
                    c.ReviewStatus == CourseReviewStatus.Archived),

                Courses = courses.Select(c => new InstructorCourseListDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    ImageUrl = c.ImageUrl,

                    StudentsCount = c.Enrollments
                        .Count(e => e.PaymentStatus == "Paid"),

                    Rating = c.AverageRating,

                    Revenue = 0,

                    Status =
                        c.Draft ? "draft" :
                        c.ReviewStatus == CourseReviewStatus.Pending ? "under-review" :
                        c.IsPublished ? "published" :
                        "draft",

                    Price = c.Price,

                    LessonsCount = c.Modules
                        .SelectMany(m => m.Lectures)
                        .Count()

                }).ToList()
            };

            return GeneralResult<InstructorMyCoursesResponseDto>
                .SuccessResult(response);
        }
    }
}

using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Linq.Expressions;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AiSourceService : IAiSourceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AiSourceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<PagedResult<AiSourceDto>>> GetAllAsync(AiSourceFilterParams parameters)
        {
            var search = parameters.SearchTerm?.ToLower() ?? "";
            var type = parameters.Type;

            Expression<Func<AiSource, bool>> filter = s =>
                (string.IsNullOrEmpty(search) || s.TopicName.ToLower().Contains(search) || s.SourceName.ToLower().Contains(search)) &&
                (string.IsNullOrEmpty(type) || type == "all" || s.SourceType == type);

            Func<IQueryable<AiSource>, IOrderedQueryable<AiSource>>? orderBy = null;

            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var isDesc = parameters.SortDir?.ToLower() == "desc";
                orderBy = parameters.SortBy.ToLower() switch
                {
                    "requests" => q => isDesc ? q.OrderByDescending(s => s.Requests) : q.OrderBy(s => s.Requests),
                    "roadmaps" => q => isDesc ? q.OrderByDescending(s => s.Roadmaps) : q.OrderBy(s => s.Roadmaps),
                    _ => q => q.OrderByDescending(s => s.CreatedAt)
                };
            }

            var (items, totalCount) = await _unitOfWork.AiSources.GetPagedAsync(
                filter: filter,
                orderBy: orderBy,
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize
            );

            var dtos = items.Select(s => new AiSourceDto
            {
                Id = s.Id,
                TopicName = s.TopicName,
                SourceName = s.SourceName,
                SourceUrl = s.SourceUrl,
                Requests = s.Requests,
                Roadmaps = s.Roadmaps,
                SourceType = s.SourceType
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

            var result = new PagedResult<AiSourceDto> { Items = dtos, Metadata = metadata };
            return GeneralResult<PagedResult<AiSourceDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<AiSourceDto>> UpdateAsync(int id, UpdateAiSourceDto dto)
        {
            var source = await _unitOfWork.AiSources.GetByIdAsync(id);
            if (source == null)
                return GeneralResult<AiSourceDto>.NotFoundResult("AI source not found.");

            if (!string.IsNullOrEmpty(dto.SourceUrl))
                source.SourceUrl = dto.SourceUrl;

            if (!string.IsNullOrEmpty(dto.SourceType))
                source.SourceType = dto.SourceType;

            _unitOfWork.AiSources.Update(source);
            await _unitOfWork.SaveChangesAsync();

            var result = new AiSourceDto
            {
                Id = source.Id,
                TopicName = source.TopicName,
                SourceName = source.SourceName,
                SourceUrl = source.SourceUrl,
                Requests = source.Requests,
                Roadmaps = source.Roadmaps,
                SourceType = source.SourceType
            };

            return GeneralResult<AiSourceDto>.SuccessResult(result, "Source updated successfully.");
        }
    }
}

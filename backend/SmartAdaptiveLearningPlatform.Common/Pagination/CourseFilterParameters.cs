using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.Common
{
    public class CourseFilterParameters : PaginationParameters
    {
        public string? SearchTerm { get; set; }        
        public string? Level { get; set; }            
        public string? Language { get; set; }         
        public bool? HasSubtitles { get; set; }       
        public int? MinDuration { get; set; }         
        public int? MaxDuration { get; set; }         
        public decimal? MinRating { get; set; }
        public int? CategoryId { get; set; }
        public string? OrderBy { get; set; }
        public bool? IncludeUnpublished { get; set; }
    }
}

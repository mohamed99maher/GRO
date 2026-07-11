using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseRatingRepository : GenericRepo<CourseRating>, ICourseRatingRepository
    {
        public CourseRatingRepository(AppDbContext context) : base(context)
        {

        }
    }
}

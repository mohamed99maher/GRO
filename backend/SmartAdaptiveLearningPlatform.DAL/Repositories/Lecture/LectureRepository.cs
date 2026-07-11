using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class LectureRepository : GenericRepo<Lecture>, ILectureRepository
    {
        public LectureRepository(AppDbContext context):base(context)
        {
            
        }
    }
}

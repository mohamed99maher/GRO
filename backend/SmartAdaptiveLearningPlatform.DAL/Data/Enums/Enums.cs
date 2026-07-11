using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public enum CourseLevel
    {
        AllLevels,
        Beginner,
        Intermediate,
        Advanced
    }

    public enum CourseLanguage
    {
        Arabic,
        English,
        French,
        Spanish
    }

    public enum InstructorApplicationDecision
    {
        Pending,
        Accepted,
        NotEligible,
        Rejected
    }

    public enum CourseReviewStatus
    {
        None,
        Pending,
        Approved,
        Rejected,
        Archived,
    }
}

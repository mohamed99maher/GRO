using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IWithdrawalRequestRepo : IGenericRepo<WithdrawalRequest>
    {
        Task<IEnumerable<WithdrawalRequest>> GetAllWithInstructorAsync();
    }
}

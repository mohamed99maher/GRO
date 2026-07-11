using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IInstructorWalletRepo : IGenericRepo<InstructorWallet>
    {
        Task<InstructorWallet?> GetByInstructorIdAsync(string instructorId);
    }
}

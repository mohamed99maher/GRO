using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IWalletService
    {
        Task<GeneralResult<WalletResponseDto>> GetWalletBalanceAsync(string instructorId);
        Task<GeneralResult> RequestWithdrawalAsync(WithdrawRequestDto dto);

        Task<GeneralResult> ApproveWithdrawalAsync(int requestId, string adminNotes);
        Task<GeneralResult> RejectWithdrawalAsync(int requestId, string adminNotes);

        Task<GeneralResult<IEnumerable<AdminWithdrawalRequestDto>>> GetAllWithdrawalRequestsAsync(string? status = null);

        Task<GeneralResult<List<InstructorPaymentMethodDto>>> GetPaymentMethodsAsync(string instructorId);

        Task<GeneralResult> AddPaymentMethodAsync(string instructorId, CreateInstructorPaymentMethodDto dto);

        Task<GeneralResult> DeletePaymentMethodAsync(int id, string instructorId);

        Task<GeneralResult<List<WithdrawalHistoryDto>>> GetWithdrawalHistoryAsync(string instructorId);

    }
}

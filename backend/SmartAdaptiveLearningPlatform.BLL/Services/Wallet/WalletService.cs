using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WalletService : IWalletService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WalletService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<WalletResponseDto>> GetWalletBalanceAsync(string instructorId)
        {
            var wallet = await _unitOfWork.InstructorWalletRepo
                .GetByInstructorIdAsync(instructorId);

            if (wallet == null)
                return GeneralResult<WalletResponseDto>.FailResult("Wallet not found.");

            var instructor = await _unitOfWork.InstructorProfileRepo
                .GetByInstructorIdAsync(instructorId);

            var withdrawals = await _unitOfWork.WithdrawalRequestRepo
                .GetAllGenericAsync(
                    x => x.InstructorId == instructorId &&
                         x.Status == "Approved");

            var todayRevenue = 0m;

            var dto = new WalletResponseDto
            {
                FullName = instructor == null
                    ? ""
                    : $"{instructor.Instructor.FirstName} {instructor.Instructor.LastName}",

                TotalRevenue = wallet.TotalEarnings,

                CurrentBalance = wallet.CurrentBalance,

                TotalEarnings = withdrawals.Sum(x => x.Amount),

                TodayRevenue = todayRevenue
            };

            return GeneralResult<WalletResponseDto>.SuccessResult(dto);
        }

        public async Task<GeneralResult> RequestWithdrawalAsync(WithdrawRequestDto dto)
        {
            var wallet = await _unitOfWork.InstructorWalletRepo.GetByInstructorIdAsync(dto.InstructorId);

            if (wallet == null)
                return GeneralResult.FailResult("Wallet not found.");

            if (wallet.CurrentBalance < dto.Amount)
                return GeneralResult.FailResult("Insufficient balance.");

            wallet.CurrentBalance -= dto.Amount;
            wallet.PendingBalance += dto.Amount;

            var request = new WithdrawalRequest
            {
                InstructorId = dto.InstructorId,
                Amount = dto.Amount,
                PayoutMethod = dto.PayoutMethod,
                PayoutDetails = dto.PayoutDetails,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            _unitOfWork.WithdrawalRequestRepo.Create(request);
            _unitOfWork.InstructorWalletRepo.Update(wallet);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Withdrawal request submitted successfully.");
        }

        public async Task<GeneralResult> ApproveWithdrawalAsync(int requestId, string adminNotes)
        {
            var request = await _unitOfWork.WithdrawalRequestRepo.GetByIdAsync(requestId);
            if (request == null || request.Status != "Pending")
                return GeneralResult.FailResult("Invalid request.");

            var wallet = await _unitOfWork.InstructorWalletRepo.GetByInstructorIdAsync(request.InstructorId);
            if (wallet == null)
            {
                return GeneralResult.FailResult("Wallet not found for this request.");
            }

            wallet.PendingBalance -= request.Amount;


            request.Status = "Approved";
            request.AdminNotes = adminNotes;
            request.ProcessedAt = DateTime.Now;

            _unitOfWork.WithdrawalRequestRepo.Update(request);
            _unitOfWork.InstructorWalletRepo.Update(wallet);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Withdrawal approved successfully.");
        }

        public async Task<GeneralResult> RejectWithdrawalAsync(int requestId, string adminNotes)
        {
            var request = await _unitOfWork.WithdrawalRequestRepo.GetByIdAsync(requestId);
            if (request == null || request.Status != "Pending")
                return GeneralResult.FailResult("Invalid request.");

            var wallet = await _unitOfWork.InstructorWalletRepo.GetByInstructorIdAsync(request.InstructorId);

            wallet.PendingBalance -= request.Amount;
            wallet.CurrentBalance += request.Amount;

            request.Status = "Rejected";
            request.AdminNotes = adminNotes;
            request.ProcessedAt = DateTime.Now;

            _unitOfWork.WithdrawalRequestRepo.Update(request);
            _unitOfWork.InstructorWalletRepo.Update(wallet);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Withdrawal rejected and funds returned.");
        }

        public async Task<GeneralResult<IEnumerable<AdminWithdrawalRequestDto>>> GetAllWithdrawalRequestsAsync(string? status = null)
        {
            var requests = await _unitOfWork.WithdrawalRequestRepo.GetAllWithInstructorAsync();

            if (!string.IsNullOrEmpty(status))
            {
                requests = requests.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var dtos = requests.Select(r => new AdminWithdrawalRequestDto
            {
                Id = r.Id,
                InstructorId = r.InstructorId,
                InstructorFullName = r.Instructor != null ? $"{r.Instructor.FirstName} {r.Instructor.LastName}" : "Unknown Instructor",
                Amount = r.Amount,
                PayoutMethod = r.PayoutMethod,
                PayoutDetails = r.PayoutDetails,
                Status = r.Status,
                AdminNotes = r.AdminNotes,
                CreatedAt = r.CreatedAt,
                ProcessedAt = r.ProcessedAt
            }).OrderByDescending(r => r.CreatedAt).ToList();

            return GeneralResult<IEnumerable<AdminWithdrawalRequestDto>>.SuccessResult(dtos, "Retrieved successfully.");
        }


        public async Task<GeneralResult<List<InstructorPaymentMethodDto>>> GetPaymentMethodsAsync(string instructorId)
        {
            var methods = await _unitOfWork.InstructorPaymentMethodRepo
                .GetByInstructorIdAsync(instructorId);

            var result = methods.Select(x => new InstructorPaymentMethodDto
            {
                Id = x.Id,
                Method = x.PaymentMethod,
                Details = x.PaymentDetails,
                IsDefault = x.IsDefault
            }).ToList();

            return GeneralResult<List<InstructorPaymentMethodDto>>
                .SuccessResult(result, "Success");
        }

        public async Task<GeneralResult> AddPaymentMethodAsync(
    string instructorId,
    CreateInstructorPaymentMethodDto dto)
        {
            if (dto.IsDefault)
            {
                var currentMethods = await _unitOfWork
                    .InstructorPaymentMethodRepo
                    .GetByInstructorIdAsync(instructorId);

                foreach (var item in currentMethods)
                {
                    item.IsDefault = false;
                    _unitOfWork.InstructorPaymentMethodRepo.Update(item);
                }
            }

            var method = new InstructorPaymentMethod
            {
                InstructorId = instructorId,
                PaymentMethod = dto.Method,
                PaymentDetails = dto.Details,
                IsDefault = dto.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.InstructorPaymentMethodRepo.Create(method);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Payment method added successfully.");
        }

        public async Task<GeneralResult> DeletePaymentMethodAsync(
    int id,
    string instructorId)
        {
            var method = await _unitOfWork
                .InstructorPaymentMethodRepo
                .GetByIdAsync(id, instructorId);

            if (method == null)
                return GeneralResult.FailResult("Payment method not found.");

            _unitOfWork.InstructorPaymentMethodRepo.Delete(method);

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult.SuccessResult("Payment method deleted successfully.");
        }

        public async Task<GeneralResult<List<WithdrawalHistoryDto>>> GetWithdrawalHistoryAsync(string instructorId)
        {
            var history = await _unitOfWork.WithdrawalRequestRepo
                .GetAllGenericAsync(x => x.InstructorId == instructorId);

            var result = history
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new WithdrawalHistoryDto
                {
                    Date = x.CreatedAt,
                    Method = x.PayoutMethod,
                    Amount = x.Amount,
                    Status = x.Status
                })
                .ToList();

            return GeneralResult<List<WithdrawalHistoryDto>>
                .SuccessResult(result);
        }
    }
}
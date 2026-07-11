using FluentValidation;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Resend;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AuthService : IAuthService
    {
        private static readonly ConcurrentDictionary<string, LoginAttemptRecord> _loginAttempts = new();

        private class LoginAttemptRecord
        {
            public List<DateTime> FailedAttempts { get; set; } = new();
            public DateTime? BlockedUntil { get; set; }
        }
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;
        private readonly IValidator<RegisterDto> _registerValidator;
        private readonly IValidator<LoginDto> _loginValidator;
        private readonly IGoogleAuthService _googleAuthService;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly FrontendSettings _frontendSettings;
        private readonly AppDbContext _context;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IOptions<JwtSettings> jwtSettings,
            IValidator<RegisterDto> registerValidator,
            IValidator<LoginDto> loginValidator,
            IGoogleAuthService googleAuthService,
            ITokenService tokenService,
            IEmailService emailService,
            IOptions<FrontendSettings> frontendSettings,
            AppDbContext context)
        {
            _userManager = userManager;
            _jwtSettings = jwtSettings.Value;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _googleAuthService = googleAuthService;
            _tokenService = tokenService;
            _emailService = emailService;
            _frontendSettings = frontendSettings.Value;
            _context = context;
        }

        public async Task<GeneralResult> RegisterAsync(
            RegisterDto dto)
        {
            var validationResult =
                await _registerValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return GeneralResult.FailResult(
                    string.Join(", ",
                        validationResult.Errors
                            .Select(x => x.ErrorMessage)));
            }

            if (await _userManager.FindByEmailAsync(dto.Email)
                is not null)
            {
                return GeneralResult.FailResult(
                    "Email already exists");
            }

            if (await _userManager.FindByNameAsync(dto.UserName)
                is not null)
            {
                return GeneralResult.FailResult(
                    "Username already exists");
            }

            var user = new ApplicationUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                UserName = dto.UserName,
                CreatedAt = DateTime.UtcNow
            };

            var result =
                await _userManager.CreateAsync(
                    user,
                    dto.Password);

            if (!result.Succeeded)
            {
                return GeneralResult.FailResult(
                    string.Join(", ",
                        result.Errors
                            .Select(x => x.Description)));
            }

            await _userManager.AddToRoleAsync(
                user,
                Roles.Student);

            

            try
            {
                await SendEmailConfirmationAsync(user.Email!);
            }
            catch (Exception)
            {
                return GeneralResult.SuccessResult(
                    "Registration successful, but we couldn't send the verification email. Please request another verification email.");
            }
            return GeneralResult.SuccessResult(
                "Registration successful. Please verify your email.");
        }

        public async Task<GeneralResult<TokenDto>> LoginAsync(
            LoginDto dto)
        {
            var validationResult =
                await _loginValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                return GeneralResult<TokenDto>.FailResult(
                    string.Join(", ",
                        validationResult.Errors
                            .Select(x => x.ErrorMessage)));
            }

            var key = dto.Email.ToLower().Trim();
            if (_loginAttempts.TryGetValue(key, out var attempt) && attempt.BlockedUntil > DateTime.UtcNow)
            {
                var remaining = (int)(attempt.BlockedUntil.Value - DateTime.UtcNow).TotalMinutes;
                return GeneralResult<TokenDto>.FailResult(
                    $"Too many login attempts. Please try again in {remaining} minute(s).");
            }

            var user =
                await _userManager.FindByEmailAsync(
                    dto.Email);

            if (user is null)
            {
                RecordFailedAttempt(key);
                return GeneralResult<TokenDto>
                    .FailResult(
                        "Invalid email or password");
            }

            var validPassword =
                await _userManager.CheckPasswordAsync(
                    user,
                    dto.Password);

            if (!validPassword)
            {
                RecordFailedAttempt(key);
                return GeneralResult<TokenDto>
                    .FailResult(
                        "Invalid email or password");
            }

            _loginAttempts.TryRemove(key, out _);

            var roles =
                await _userManager.GetRolesAsync(user);

            var accessToken =
                _tokenService.GenerateAccessToken(
                    user,
                    roles);

            var refreshToken =
                _tokenService.GenerateRefreshToken();

            var refreshTokenHash =
                _tokenService.HashRefreshToken(
                    refreshToken);

            var refreshTokenEntity =
                new RefreshToken
                {
                    TokenHash = refreshTokenHash,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenLifetimeInDays),
                    UserId = user.Id
                };
            user.RefreshTokens.Add(refreshTokenEntity);

            var updateResult =
                await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return GeneralResult<TokenDto>
                    .FailResult(
                        "Failed to save refresh token.");
            }
return GeneralResult<TokenDto>
                    .SuccessResult(
                        new TokenDto(
                            accessToken,
                            refreshToken,
                            _jwtSettings.DurationInMinutes,
                            "Bearer",
                            user.FirstName,
                            user.LastName,
                            user.ProfilePictureUrl));
        }

        private static void RecordFailedAttempt(string key)
        {
            var record = _loginAttempts.GetOrAdd(key, _ => new LoginAttemptRecord());
            var now = DateTime.UtcNow;
            record.FailedAttempts.Add(now);
            record.FailedAttempts.RemoveAll(t => t < now.AddMinutes(-1));
            if (record.FailedAttempts.Count >= 5)
                record.BlockedUntil = now.AddMinutes(30);
        }

        public async Task<GeneralResult<TokenDto>> GoogleLoginAsync(GoogleLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.IdToken))
            {
                return GeneralResult<TokenDto>
                    .FailResult("Google token is required");
            }
            try
            {
                var payload =
                    await _googleAuthService
                        .ValidateTokenAsync(dto.IdToken);

                var user =
                    await _userManager
                        .FindByEmailAsync(
                            payload.Email);

                if (user is null)
                {
                    user = new ApplicationUser
                    {
                        Email = payload.Email,
                        UserName = payload.Email,
                        FirstName = payload.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries) is var nameParts && nameParts.Length > 0 ? nameParts[0] : payload.Name,
                        LastName = nameParts.Length > 1 ? string.Join(" ", nameParts.Skip(1)) : "",
                        EmailConfirmed = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    var createResult =
                        await _userManager.CreateAsync(user);

                    if (!createResult.Succeeded)
                    {
                        return GeneralResult<TokenDto>
                            .FailResult(
                                string.Join(", ",
                                    createResult.Errors
                                        .Select(x => x.Description)));
                    }

                    var roleResult =
                        await _userManager.AddToRoleAsync(
                            user,
                            Roles.Student);

                    if (!roleResult.Succeeded)
                    {
                        return GeneralResult<TokenDto>
                            .FailResult(
                                string.Join(", ",
                                    roleResult.Errors
                                        .Select(x => x.Description)));
                    }
                }

                var roles =
                    await _userManager.GetRolesAsync(user);

                var accessToken =
                    _tokenService.GenerateAccessToken(
                        user,
                        roles);

                var refreshToken =
                    _tokenService.GenerateRefreshToken();

                var refreshTokenHash =
                    _tokenService.HashRefreshToken(
                        refreshToken);

                var refreshTokenEntity =
                    new RefreshToken
                    {
                        TokenHash = refreshTokenHash,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenLifetimeInDays),
                        UserId = user.Id
                    };
                user.RefreshTokens.Add(refreshTokenEntity);

                var updateResult =
                    await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    return GeneralResult<TokenDto>
                        .FailResult(
                            "Failed to save refresh token.");
                }

                return GeneralResult<TokenDto>
                    .SuccessResult(
                        new TokenDto(
                            accessToken,
                            refreshToken,
                            _jwtSettings.DurationInMinutes,
                            user.FirstName,
                            user.LastName,
                            user.ProfilePictureUrl));
            }
            catch (InvalidJwtException)
            {
                return GeneralResult<TokenDto>
                    .FailResult("Invalid Google token");
            }
            catch (Exception)
            {
                return GeneralResult<TokenDto>
                    .FailResult("Google authentication failed");
            }
        }

        private const int OtpLifetimeInMinutes = 10;
        private const int OtpMaxAttempts = 5;

        private static string GenerateOtpCode()
        {
            // Cryptographically secure 6-digit code, zero-padded (000000-999999)
            var value = System.Security.Cryptography.RandomNumberGenerator.GetInt32(0, 1_000_000);
            return value.ToString("D6");
        }

        private static string HashOtpCode(string code)
        {
            var bytes = System.Security.Cryptography.SHA256.HashData(
                Encoding.UTF8.GetBytes(code));
            return Convert.ToHexString(bytes);
        }

        public async Task<GeneralResult> SendEmailConfirmationAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
            {
                return GeneralResult.FailResult(
                    "User not found.");
            }
            if (user.EmailConfirmed)
            {
                return GeneralResult.SuccessResult(
                    "Email already verified.");
            }

            // Invalidate any previously issued, still-active codes for this user
            var oldOtps = await _context.EmailOtps
                .Where(x => x.UserId == user.Id && x.UsedAt == null)
                .ToListAsync();

            foreach (var old in oldOtps)
            {
                old.UsedAt = DateTime.UtcNow;
            }

            var code = GenerateOtpCode();

            var otp = new EmailOtp
            {
                UserId = user.Id,
                CodeHash = HashOtpCode(code),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(OtpLifetimeInMinutes)
            };

            _context.EmailOtps.Add(otp);
            await _context.SaveChangesAsync();

            var body =
                $"""
        <h2>Verify your email</h2>

        <p>Your verification code is:</p>

        <h1 style="letter-spacing: 4px;">{code}</h1>

        <p>This code expires in {OtpLifetimeInMinutes} minutes. If you didn't request this, you can safely ignore this email.</p>
        """;

            await _emailService.SendEmailAsync(
                user.Email!,
                "Verify your email",
                body);

            return GeneralResult.SuccessResult(
                "Verification code sent.");
        }

        public async Task<GeneralResult> ConfirmEmailAsync(VerifyEmailOtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Code))
            {
                return GeneralResult.FailResult(
                    "Email and code are required.");
            }

            var user =
                await _userManager.FindByEmailAsync(dto.Email);

            if (user is null)
            {
                return GeneralResult.FailResult(
                    "Invalid email or code.");
            }

            if (user.EmailConfirmed)
            {
                return GeneralResult.SuccessResult(
                    "Email already confirmed.");
            }

            var otp = await _context.EmailOtps
                .Where(x => x.UserId == user.Id && x.UsedAt == null)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp is null)
            {
                return GeneralResult.FailResult(
                    "Invalid or expired code. Please request a new one.");
            }

            if (otp.IsExpired)
            {
                return GeneralResult.FailResult(
                    "This code has expired. Please request a new one.");
            }

            if (otp.Attempts >= OtpMaxAttempts)
            {
                return GeneralResult.FailResult(
                    "Too many incorrect attempts. Please request a new code.");
            }

            var codeHash = HashOtpCode(dto.Code.Trim());

            if (!string.Equals(codeHash, otp.CodeHash, StringComparison.OrdinalIgnoreCase))
            {
                otp.Attempts++;
                await _context.SaveChangesAsync();

                return GeneralResult.FailResult(
                    "Invalid or expired code. Please request a new one.");
            }

            otp.UsedAt = DateTime.UtcNow;

            user.EmailConfirmed = true;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return GeneralResult.FailResult(
                    string.Join(", ",
                        result.Errors
                            .Select(x => x.Description)));
            }

            await _context.SaveChangesAsync();

            return GeneralResult.SuccessResult(
                "Email verified successfully.");
        }

        public async Task<GeneralResult> LogoutAsync(LogoutDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RefreshToken))
                return GeneralResult.FailResult("Refresh token is required.");

            var refreshTokenHash = _tokenService.HashRefreshToken(dto.RefreshToken);

            // Load user with tokens
            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.RefreshTokens.Any(rt => rt.TokenHash == refreshTokenHash));

            if (user is null)
                return GeneralResult.FailResult("Invalid refresh token.");

            var storedToken = await _context.RefreshTokens.Include(r => r.User).SingleOrDefaultAsync(r => r.TokenHash == refreshTokenHash);
            if (storedToken is null)
                return GeneralResult.FailResult("Invalid refresh token.");

            // Revoke the token
            storedToken.RevokedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return GeneralResult.FailResult("Failed to revoke refresh token(s).");

            return GeneralResult.SuccessResult("Logged out successfully.");
        }


        public async Task<GeneralResult<TokenDto>> RefreshTokenAsync(RefreshTokenDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AccessToken) || string.IsNullOrWhiteSpace(dto.RefreshToken))
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");

            ClaimsPrincipal principal;
            try
            {
                principal = _tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
            }
            catch (SecurityTokenException)
            {
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");
            }
            catch (ArgumentException)
            {
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");
            }

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");

            var user = await _userManager.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user is null)
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");

            var refreshTokenHash = _tokenService.HashRefreshToken(dto.RefreshToken);
            var storedToken = await _context.RefreshTokens.Include(r => r.User).SingleOrDefaultAsync(r => r.TokenHash == refreshTokenHash);

            if (storedToken is null)
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");

            if (storedToken.RevokedAt != null)
            {
                foreach (var rt in user.RefreshTokens.Where(r => r.RevokedAt == null))
                {
                    rt.RevokedAt = DateTime.UtcNow;
                }

                var revokeResult = await _userManager.UpdateAsync(user);
                if (!revokeResult.Succeeded)
                    return GeneralResult<TokenDto>.FailResult("Failed to revoke sessions.");

                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");
            }

            if (storedToken.ExpiresAt <= DateTime.UtcNow)
                return GeneralResult<TokenDto>.FailResult("Invalid or expired refresh token.");

            storedToken.RevokedAt = DateTime.UtcNow;

            var newRefreshToken = _tokenService.GenerateRefreshToken();
            var newRefreshTokenHash = _tokenService.HashRefreshToken(newRefreshToken);

            user.RefreshTokens.Add(new RefreshToken
            {
                TokenHash = newRefreshTokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.DurationInMinutes),
                UserId = user.Id,
            });

            var roles = await _userManager.GetRolesAsync(user);
            var newAccessToken = _tokenService.GenerateAccessToken(user, roles);

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return GeneralResult<TokenDto>.FailResult("Failed to update refresh token.");

            return GeneralResult<TokenDto>.SuccessResult(
                new TokenDto(newAccessToken, newRefreshToken, _jwtSettings.DurationInMinutes,"Bearer" ,user.FirstName, user.LastName, user.ProfilePictureUrl));
        }

        public async Task<GeneralResult> ResendEmailConfirmationAsync(
            ResendEmailConfirmationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return GeneralResult.FailResult(
                    "Email is required.");
            }

            var user =
                await _userManager.FindByEmailAsync(dto.Email);

            // Case 1: User does not exist
            if (user is null)
            {
                return GeneralResult.SuccessResult(
                    "If an account with this email exists, a verification email has been sent.");
            }

            // Case 2: Email already verified
            if (user.EmailConfirmed)
            {
                return GeneralResult.SuccessResult(
                    "Email is already verified.");
            }

            // Case 3: User exists but is not verified
            var result =
                await SendEmailConfirmationAsync(user.Email!);

            if (!result.Success)
            {
                return result;
            }

            return GeneralResult.SuccessResult(
                "If an account with this email exists, a verification email has been sent.");
        }
        public async Task<GeneralResult> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user is null || !user.EmailConfirmed)
                return GeneralResult.SuccessResult(
                    "If that email is registered and confirmed, a reset link has been sent.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebUtility.UrlEncode(token);

            var resetLink =
                $"{_frontendSettings.BaseUrl}/auth/reset-password" +
                $"?userId={user.Id}" +
                $"&token={token}";


            var body =
                $"""
                <h2>Reset your password</h2>
                <p>Click the link below to set a new password. This link is valid for 1 hour.</p>
                <a href="{resetLink}">Reset Password</a>
                <p>If you didn't request this, you can safely ignore this email.</p>
                """;

            await _emailService.SendEmailAsync(
                user.Email!,
                "Reset your password",
                body);

            return GeneralResult.SuccessResult(
                "If that email is registered and confirmed, a reset link has been sent.");
        }

        public async Task<GeneralResult> ResetPasswordAsync(ResetPasswordConfirmDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);

            if (user is null)
                return GeneralResult.FailResult("Invalid password reset request.");


            var result = await _userManager.ResetPasswordAsync(
                user,
                dto.Token,
                dto.NewPassword);

            if (!result.Succeeded)
                return GeneralResult.FailResult(
                    string.Join(", ",
                        result.Errors.Select(x => x.Description)));

            return GeneralResult.SuccessResult("Password has been reset successfully.");
        }

    }
}
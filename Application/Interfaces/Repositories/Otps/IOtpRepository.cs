

using Domain.Commons.Enums.Otps;
using Domain.Entities.Otps;
using static System.Net.WebRequestMethods;

namespace Application.Interfaces.Repositories.Otps;

public interface IOtpRepository
{
    Task<OTP> GenerateAndAddOtpAsync(string userId, string forOtp, OtpSentOn otpSentOn, CancellationToken cancellationToken);
}

using DMS.Application.Features.Dental;
using DMS.Domain.Entities;

namespace DMS.Infrastructure.Insurance;

public interface IInsurancePayerAdapter
{
    string AdapterType { get; }
    Task<EligibilityVerificationResult> VerifyEligibilityAsync(PatientInsurancePolicy policy, InsuranceProvider provider, CancellationToken ct = default);
    Task<ClaimSubmissionResult> SubmitClaimAsync(DentalClaim claim, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default);
    Task<PreauthSubmissionResult> SubmitPreauthorizationAsync(PreauthorizationRequest preauth, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default);
    Task<FormattedClaimPayload> GenerateExportPayloadAsync(DentalClaim claim, InsuranceProvider provider, InsurancePlan plan, CancellationToken ct = default);
}

public interface IInsurancePayerAdapterFactory
{
    IInsurancePayerAdapter GetAdapter(string submissionMode);
}

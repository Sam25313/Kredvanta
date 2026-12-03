using Kredvanta.Data;
using Kredvanta.Models.Applications;
using Kredvanta.Models.Contracts;
using Kredvanta.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Services.Workflow;

// Checks the persisted state that must exist before the signature is recorded.
public class AgreementReadinessGuard : ITransitionGuard
{
    private readonly ApplicationDbContext _db;
    public AgreementReadinessGuard(ApplicationDbContext db) => _db = db;

    public async Task<string?> CheckAsync(LoanApplication app, LoanApplicationStatus to, CancellationToken ct)
    {
        if (to != LoanApplicationStatus.ReadyForDisbursement) return null;

        var agreement = await _db.LoanAgreements.AsNoTracking()
            .Include(a => a.LoanOffer)
            .Where(a => a.LoanApplicationId == app.Id
                        && (a.Status == AgreementStatus.Signed || a.Status == AgreementStatus.Generated))
            .OrderByDescending(a => a.GeneratedAt).FirstOrDefaultAsync(ct);

        if (agreement is null) return "There is no agreement waiting for a signature.";
        if (agreement.LoanOffer.Status != OfferStatus.Accepted) return "The offer has not been accepted.";
        if (agreement.LoanOffer.ExpiresAt <= DateTime.UtcNow) return "The offer has expired.";
        if (OfferService.Hash(agreement.Text) != agreement.Sha256Hash) return "The agreement failed its integrity check.";
        var signaturePersisted = await _db.AgreementSignatures.AsNoTracking().AnyAsync(s =>
            s.LoanAgreementId == agreement.Id && s.AgreementHash == agreement.Sha256Hash, ct);
        var signaturePending = _db.ChangeTracker.Entries<AgreementSignature>().Any(e =>
            e.State == Microsoft.EntityFrameworkCore.EntityState.Added
            && e.Entity.LoanAgreementId == agreement.Id
            && e.Entity.AgreementHash == agreement.Sha256Hash);
        if (!signaturePersisted && !signaturePending)
            return "The agreement signature could not be verified.";
        return null;
    }
}
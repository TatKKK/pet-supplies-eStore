using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using pet_supplies_eStore.Domain.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Persistence.Interceptors
{
    public sealed class AuditingSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly TimeProvider _timeProvider;
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public AuditingSaveChangesInterceptor(TimeProvider timeProvider,
            IHttpContextAccessor? httpContextAccessor = null)
        {
            _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
            _httpContextAccessor = httpContextAccessor;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            if (eventData.Context is DbContext ctx) ApplyAuditing(ctx.ChangeTracker);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is DbContext context) ApplyAuditing(context.ChangeTracker);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void ApplyAuditing(ChangeTracker tracker)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var user = GetUserIdentifier();

            foreach (var entry in tracker.Entries().Where(e =>
                         e.State == EntityState.Added ||
                         e.State == EntityState.Modified ||
                         e.State == EntityState.Deleted))
            {
                // Soft-delete: convert physical delete into soft-delete when supported.
                if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable soft)
                {
                    entry.State = EntityState.Modified; // prevent physical deletion
                    soft.IsDeleted = true;
                    soft.DeletedAt = now;
                    soft.DeletedBy = user;

                    // also stamp Updated* if auditable
                    if (entry.Entity is IAuditable aud)
                    {
                        aud.UpdatedAt = now;
                        aud.UpdatedBy = user;
                    }

                    continue;
                }

                // Auditing for add/modify
                if (entry.Entity is IAuditable auditable)
                {
                    if (entry.State == EntityState.Added)
                    {
                        auditable.CreatedAt = now;
                        auditable.CreatedBy = user;
                        auditable.UpdatedAt = now;
                        auditable.UpdatedBy = user;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        auditable.UpdatedAt = now;
                        auditable.UpdatedBy = user;
                    }
                }
            }
        }

        private string GetUserIdentifier()
        {
            var principal = _httpContextAccessor?.HttpContext?.User;
            if (principal?.Identity?.IsAuthenticated == true)
            {
                return principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? principal.FindFirst(ClaimTypes.Name)?.Value
                       ?? "user";
            }

            return "system";
        }
    }
}

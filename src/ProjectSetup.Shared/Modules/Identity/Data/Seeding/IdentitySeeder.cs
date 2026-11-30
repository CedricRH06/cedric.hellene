using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Data.Seeding;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.Identity.Domain.Models;

namespace ProjectSetup.Shared.Modules.Identity.Data.Seeding
{
    /// <summary>
    /// Sample users for local development. Idempotent: a user is added only when its email does not exist yet
    /// (deleted rows included), so it can run alongside src/docker/postgres/02-seed.sql.
    /// </summary>
    public class IdentitySeeder(IdentityAppDbContext db, ILogger<IdentitySeeder> logger) : IDataSeeder
    {
        public int Order => 0;

        private static readonly string[] FirstNames =
        [
            "Amelia", "Ravi", "Sophie", "Kevin", "Priya", "Lucas", "Chloé", "Arjun", "Emma", "Yusuf",
            "Léa", "Daniel", "Anisha", "Thomas", "Mei", "Olivier", "Zara", "Nikhil", "Camille", "Ethan"
        ];

        private static readonly string[] LastNames =
        [
            "Martin", "Ramdin", "Laurent", "Wong", "Doorgakant", "Bernard", "Lebon", "Gopee", "Dubois", "Khan",
            "Moreau", "Ah Kee", "Seebun", "Fontaine", "Li", "Perrine", "Bhugun", "Persand", "Rivière", "Chan"
        ];

        public async Task SeedAsync(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var samples = new List<User>
            {
                new() { Email = "admin@projectsetup.local", Name = "Admin User", LastLogin = now.AddHours(-1), CreatedDate = now.AddDays(-90) },
                new() { Email = "support@projectsetup.local", Name = "Support Team", LastLogin = now.AddDays(-1), CreatedDate = now.AddDays(-85) },
            };

            // 40 people with deterministic, varied data: some never logged in, some disabled, a few soft-deleted.
            for (var i = 0; i < 40; i++)
            {
                var first = FirstNames[i % FirstNames.Length];
                var last = LastNames[(i * 7 + 3 + i / FirstNames.Length * 5) % LastNames.Length]; // second round gets other surnames
                var created = now.AddDays(-(80 - i * 2)).AddHours(-i);
                samples.Add(new User
                {
                    Email = $"{Slug(first)}.{Slug(last)}{(i >= FirstNames.Length ? i.ToString() : "")}@example.com",
                    Name = $"{first} {last}",
                    CreatedDate = created,
                    ModifiedDate = created,
                    LastLogin = i % 4 == 3 ? null : now.AddDays(-(i % 15)).AddMinutes(-i * 13),
                    Disabled = i % 9 == 8,
                    DeletedDate = i % 13 == 12 ? now.AddDays(-(i % 5) - 1) : null,
                });
            }

            var existing = await db.Users.IgnoreQueryFilters().Select(u => u.Email).ToListAsync(ct);
            var known = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);
            var toAdd = samples.Where(s => known.Add(s.Email)).ToList();
            if (toAdd.Count == 0)
            {
                logger.LogInformation("Identity seed: nothing to add");
                return;
            }

            foreach (var u in toAdd)
            {
                u.Id = Guid.NewGuid();
                u.ModifiedDate ??= u.CreatedDate;
            }
            db.Users.AddRange(toAdd);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Identity seed: added {Count} user(s)", toAdd.Count);
        }

        private static string Slug(string s) => new string(s.Normalize(System.Text.NormalizationForm.FormD)
            .Where(c => char.IsLetter(c) && c < 128).ToArray()).ToLowerInvariant();
    }
}

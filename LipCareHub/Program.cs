using LipCareHub.Data;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serve index.html, style.css, script.js from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// POST /api/recommend -> body: { lipType, needSpf, wantTint, flavor }
// Matches answers against the catalogue in tiers, from most to least
// specific, so flavor always gets priority over lip type.
app.MapPost("/api/recommend", (QuizAnswers answers) =>
{
    bool Spf(Product p) => p.Spf == answers.NeedSpf;
    bool Tint(Product p) => p.Tint == answers.WantTint;
    bool Flavor(Product p) => string.Equals(p.Flavor, answers.Flavor, StringComparison.OrdinalIgnoreCase);
    bool LipType(Product p) => string.Equals(p.LipType, answers.LipType, StringComparison.OrdinalIgnoreCase);

    // First tier with a match wins.
    var tiers = new List<Func<Product, bool>[]>
    {
        new Func<Product, bool>[] { Spf, Tint, Flavor, LipType }, // perfect match
        new Func<Product, bool>[] { Spf, Tint, Flavor },          // right flavor + right spf/tint
        new Func<Product, bool>[] { Flavor, LipType },             // right flavor + right lip type
        new Func<Product, bool>[] { Flavor },                      // right flavor, that's it
        new Func<Product, bool>[] { Spf, Tint, LipType },          // no flavor match exists anywhere -> fall back to spf/tint/type
        new Func<Product, bool>[] { Spf, Tint },
        new Func<Product, bool>[] { LipType },
        Array.Empty<Func<Product, bool>>(),                        // last resort: whole catalogue
    };

    List<Product> candidates = new();
    foreach (var tier in tiers)
    {
        candidates = ProductCatalog.All.Where(p => tier.All(cond => cond(p))).ToList();
        if (candidates.Count > 0)
            break;
    }

    // Break ties deterministically so the same answers always give the same result.
    var seed = StableHash($"{answers.LipType}|{answers.NeedSpf}|{answers.WantTint}|{answers.Flavor}");
    var best = candidates
        .OrderBy(p => StableHash(p.Id + seed))
        .First();

    return Results.Ok(best);
});

// string.GetHashCode() is randomized per run, so use our own.
static int StableHash(string s)
{
    unchecked
    {
        var hash = 17;
        foreach (var c in s)
            hash = hash * 31 + c;
        return hash;
    }
}

// GET /api/products -> full catalogue (useful for debugging)
app.MapGet("/api/products", () => Results.Ok(ProductCatalog.All));

app.Run();

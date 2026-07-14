# Lip Care Hub

A mini web app I built for my Data Analytics course. Frontend is plain HTML/CSS/JS, backend is C# using ASP.NET Core Minimal API.

## What it does

1. **Home** – title, short description, "Start the quiz" button.
2. **Quiz** – 4 questions: lip type, need for SPF, want for tint, favorite flavor.
3. **Recommendation** – the backend scores a catalogue of real lip balm products against your answers and returns the best match, along with an image, ingredients, benefits, and price.

## Product catalogue

I hand-picked 23 real lip balm products across brands like Vaseline, Nivea, Nykaa, Lakme, Dot & Key, WishCare, Maybelline Baby Lips, The Body Shop, mCaffeine, and Himalaya, covering vanilla, mint, strawberry, chocolate, coconut, coffee, and unflavored options. Where a brand had both an SPF and non-SPF version of the same flavor (e.g. Himalaya's plain Lip Balm vs. Sun Protect SPF 30), I included both so the SPF/tint questions can actually change the result.

Since this is a fixed catalogue and not a live product database, SPF/tint only change the recommendation when there are genuinely two matching products for that combination — otherwise they act as a tie-breaker.

## Project structure

```
LipCareHub/
├── LipCareHub.csproj      # ASP.NET Core project file
├── Program.cs              # API endpoints + serves the frontend
├── Data/
│   ├── Product.cs          # Product & QuizAnswers models
│   └── ProductCatalog.cs   # hard-coded lip balm products
└── wwwroot/                # static frontend, served automatically
    ├── index.html
    ├── style.css
    └── script.js
```

## How it works

- Single HTML page with three sections; JS toggles which one is visible, no page reloads.
- A back arrow lets you step back through the quiz or return from the result to change an answer.
- On the last quiz question, the frontend POSTs the answers as JSON to `/api/recommend`.
- The backend scores each product: +4 lip type match, +3 flavor match, +2 SPF match, +2 tint match, and returns the highest scorer as JSON.
- The frontend fills in the recommendation section from that response.

This is a simple rule-based recommender, which felt like a good explainable starting point for a data analytics mini project. A natural extension would be logging quiz submissions to compute things like "most common lip type" or "most requested flavor."

## Adding a real product photo

The homepage hero currently shows a drawn illustration of a lip balm tube. To swap in a real photo:

1. Find/take a photo of a lip balm you have the rights to use.
2. Save it as `wwwroot/images/lip-balm-hero.jpg`.
3. Reload the page — it'll use your photo automatically, no code changes needed.

## How to run it

Needs the **.NET 8 SDK** (https://dotnet.microsoft.com/download).

### Terminal

```bash
cd LipCareHub
dotnet run
```

Open the URL it prints (usually `http://localhost:5000`).

### VS Code

1. Install the **C# Dev Kit** extension.
2. Open the `LipCareHub` folder.
3. Press **F5** to build and run.

> If the recommendation seems stuck, stop the server, run `dotnet run` again, and hard-refresh the browser (Ctrl+Shift+R) — browsers cache `script.js` aggressively.

## Customizing

- **Add products**: edit `Data/ProductCatalog.cs`.
- **Change the look**: colors/fonts are CSS variables at the top of `wwwroot/style.css`.
- **Change quiz questions**: edit the `.quiz-step` blocks in `wwwroot/index.html` and the matching logic in `Program.cs` / `Data/Product.cs`.

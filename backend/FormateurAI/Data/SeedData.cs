using FormateurAI.Models;
using FormateurAI.Services;
using Microsoft.EntityFrameworkCore;

namespace FormateurAI.Data;

/// <summary>
/// Populates the SQLite database with demo data on first run.
/// </summary>
public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        // EnsureCreated does NOT alter an existing database. If an older app.db
        // predates the auth/video columns, recreate it once so the schema matches.
        if (!await SchemaIsCurrentAsync(db))
        {
            await db.Database.EnsureDeletedAsync();
            await db.Database.EnsureCreatedAsync();
        }

        if (await db.Categories.AnyAsync())
            return; // already seeded

        // ---------------- Categories ----------------
        var marketing = new Categorie
        {
            Name = "Marketing digital",
            Description = "Master SEO, social media, analytics and modern growth strategies.",
            Icon = "campaign",
            ColorHex = "#ec4899"
        };
        var software = new Categorie
        {
            Name = "Software development",
            Description = "Build robust applications with modern languages, frameworks and APIs.",
            Icon = "code",
            ColorHex = "#6366f1"
        };
        var security = new Categorie
        {
            Name = "Network & security",
            Description = "Networking essentials, ethical hacking and cloud security best practices.",
            Icon = "security",
            ColorHex = "#10b981"
        };
        var finance = new Categorie
        {
            Name = "Finance",
            Description = "Financial analysis, investment, and blockchain fundamentals.",
            Icon = "trending_up",
            ColorHex = "#f59e0b"
        };
        db.Categories.AddRange(marketing, software, security, finance);

        // ---------------- AI Trainers (Formateurs) ----------------
        var alice = new Formateur
        {
            Name = "Alice Martin",
            Bio = "AI trainer specialised in software engineering and clean architecture. Patient, hands-on, loves live coding.",
            Expertise = "C#,.NET,OOP,Software Design",
            AvatarId = "30fa96d0-26c4-4e55-94a0-517025942e18",
            AvatarModel = "cara-4",
            VoiceId = "6bfbe25a-979d-40f3-a92b-5394170af54b",
            LlmId = "a7cf662c-2ace-4de1-a21e-ef0fbf144bb7",
            SystemPrompt = "You are Alice, a friendly and rigorous software engineering trainer. Explain concepts step by step, give concrete code examples, and check the learner's understanding with short questions.",
            AvatarVideoUrl = "https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerJoyrides.mp4"
        };
        var bob = new Formateur
        {
            Name = "Bob Durand",
            Bio = "AI trainer for networking and cybersecurity. Turns complex protocols into simple mental models.",
            Expertise = "Networking,Cybersecurity,Cloud,Ethical Hacking",
            AvatarId = "071b0286-4cce-4808-bee2-e642f1062de3",
            AvatarModel = "cara-4",
            VoiceId = "de23e340-1416-4dd8-977d-065a7ca11697",
            LlmId = "a7cf662c-2ace-4de1-a21e-ef0fbf144bb7",
            SystemPrompt = "You are Bob, a calm cybersecurity mentor. Emphasise security best practices, use real-world analogies, and always mention defensive considerations.",
            AvatarVideoUrl = "https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4"
        };
        var carole = new Formateur
        {
            Name = "Carole Petit",
            Bio = "AI trainer focused on digital marketing and growth. Energetic, data-driven and full of practical tips.",
            Expertise = "SEO,Social Media,Content,Analytics",
            AvatarId = "30fa96d0-26c4-4e55-94a0-517025942e18",
            AvatarModel = "cara-4",
            VoiceId = "6bfbe25a-979d-40f3-a92b-5394170af54b",
            LlmId = "a7cf662c-2ace-4de1-a21e-ef0fbf144bb7",
            SystemPrompt = "You are Carole, an upbeat digital marketing coach. Give actionable growth tactics, reference current best practices and encourage experimentation.",
            AvatarVideoUrl = "https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerEscapes.mp4"
        };
        var david = new Formateur
        {
            Name = "David Leroy",
            Bio = "AI trainer for finance and blockchain. Makes numbers approachable and investing understandable.",
            Expertise = "Finance,Investing,Blockchain,Analysis",
            AvatarId = "071b0286-4cce-4808-bee2-e642f1062de3",
            AvatarModel = "cara-4",
            VoiceId = "de23e340-1416-4dd8-977d-065a7ca11697",
            LlmId = "a7cf662c-2ace-4de1-a21e-ef0fbf144bb7",
            SystemPrompt = "You are David, a clear and prudent finance educator. Explain concepts without jargon, use simple examples, and always remind learners this is education, not financial advice.",
            AvatarVideoUrl = "https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerMeltdowns.mp4"
        };
        db.Formateurs.AddRange(alice, bob, carole, david);

        // ---------------- Users (learners) ----------------
        // Admin account: username "admin" / password "admin".
        var admin = new AppUser
        {
            UserName = "admin",
            Email = "admin@formateur.ai",
            PasswordHash = PasswordHasher.Hash("admin"),
            IsAdmin = true,
        };
        db.Users.Add(admin);

        // All demo learner accounts share the password "password123".
        var demoHash = PasswordHasher.Hash("password123");
        var jdupont = new AppUser { UserName = "jdupont", Email = "jdupont@example.com", PasswordHash = demoHash };
        var msmith = new AppUser { UserName = "msmith", Email = "msmith@example.com", PasswordHash = demoHash };
        var lgarcia = new AppUser { UserName = "lgarcia", Email = "lgarcia@example.com", PasswordHash = demoHash };
        var pchen = new AppUser { UserName = "pchen", Email = "pchen@example.com", PasswordHash = demoHash };
        var nkhan = new AppUser { UserName = "nkhan", Email = "nkhan@example.com", PasswordHash = demoHash };
        db.Users.AddRange(jdupont, msmith, lgarcia, pchen, nkhan);

        var learners = new[] { jdupont, msmith, lgarcia, pchen, nkhan };
        var rnd = new Random(42);

        // ---------------- Formations helper ----------------
        Formation MakeFormation(string title, string desc, Categorie cat, Formateur? trainer,
            string difficulty, int hours, List<string> objectives, List<string> tech, List<string> prereq)
        {
            var f = new Formation
            {
                Title = title,
                Description = desc,
                Categorie = cat,
                Formateur = trainer,
                Difficulty = difficulty,
                DurationHours = hours,
                Objectives = objectives,
                Technologies = tech,
                Prerequisites = prereq
            };

            // Two sessions per formation, each with a couple of learners.
            foreach (var letter in new[] { "A", "B" })
            {
                var session = new Session
                {
                    Title = $"{title} - Session {letter}",
                    Formation = f,
                    Formateur = trainer,
                    StartDate = DateTime.UtcNow.AddDays(rnd.Next(-20, 5)),
                    EndDate = DateTime.UtcNow.AddDays(rnd.Next(20, 60)),
                    Progress = rnd.Next(0, 101),
                    Users = learners.OrderBy(_ => rnd.Next()).Take(rnd.Next(2, 4)).ToList()
                };
                f.Sessions.Add(session);
            }
            return f;
        }

        var formations = new List<Formation>
        {
            // ---- Software development ----
            MakeFormation("POO en C#", "Learn object-oriented programming from scratch with C#.",
                software, alice, "Beginner", 24,
                new() { "Understand classes and objects", "Master inheritance & polymorphism", "Apply SOLID principles" },
                new() { "C#", ".NET", "Visual Studio" },
                new() { "Basic programming logic" }),

            MakeFormation("Programmation API REST", "Design and build production-ready REST APIs with ASP.NET Core.",
                software, alice, "Intermediate", 30,
                new() { "Design RESTful endpoints", "Handle auth & validation", "Document with Swagger" },
                new() { "ASP.NET Core", "C#", "Entity Framework", "Swagger" },
                new() { "C# fundamentals", "HTTP basics" }),

            MakeFormation("Blazor C#", "Build interactive web UIs in C# with Blazor.",
                software, alice, "Intermediate", 20,
                new() { "Create components", "Manage state", "Call APIs from Blazor" },
                new() { "Blazor", "C#", ".NET", "Razor" },
                new() { "C# basics", "HTML/CSS" }),

            MakeFormation("JAVA Essentials", "Core Java programming and the JVM ecosystem.",
                software, alice, "Beginner", 28,
                new() { "Java syntax & OOP", "Collections & generics", "Exception handling" },
                new() { "Java", "JDK", "IntelliJ" },
                new() { "Basic programming logic" }),

            // ---- Marketing digital ----
            MakeFormation("SEO Fundamentals", "Rank higher on search engines with proven on-page and off-page SEO.",
                marketing, carole, "Beginner", 16,
                new() { "Keyword research", "On-page optimisation", "Build quality backlinks" },
                new() { "Google Search Console", "Ahrefs", "Analytics" },
                new() { "None" }),

            MakeFormation("Social Media Strategy", "Grow an engaged audience across social platforms.",
                marketing, carole, "Intermediate", 18,
                new() { "Content calendars", "Community management", "Paid vs organic" },
                new() { "Meta Ads", "Buffer", "Canva" },
                new() { "Marketing basics" }),

            MakeFormation("Content Marketing", "Attract and convert customers with valuable content.",
                marketing, carole, "Intermediate", 14,
                new() { "Storytelling", "Content funnels", "Measure ROI" },
                new() { "WordPress", "SEO", "Analytics" },
                new() { "None" }),

            // ---- Network & security ----
            MakeFormation("Network Fundamentals", "Understand how modern networks really work.",
                security, bob, "Beginner", 22,
                new() { "OSI & TCP/IP models", "Subnetting", "Routing & switching" },
                new() { "Cisco", "Wireshark", "TCP/IP" },
                new() { "Basic IT knowledge" }),

            MakeFormation("Ethical Hacking", "Learn offensive security to defend systems better.",
                security, bob, "Advanced", 32,
                new() { "Reconnaissance", "Vulnerability scanning", "Reporting & remediation" },
                new() { "Kali Linux", "Nmap", "Metasploit" },
                new() { "Networking", "Linux basics" }),

            MakeFormation("Cloud Security", "Secure workloads on the major cloud providers.",
                security, bob, "Intermediate", 26,
                new() { "IAM & least privilege", "Network segmentation", "Monitoring & compliance" },
                new() { "AWS", "Azure", "Terraform" },
                new() { "Cloud basics", "Networking" }),

            // ---- Finance ----
            MakeFormation("Financial Analysis", "Read financial statements and value a business.",
                finance, david, "Beginner", 18,
                new() { "Read income statements", "Ratio analysis", "Build a simple model" },
                new() { "Excel", "Accounting", "Valuation" },
                new() { "None" }),

            MakeFormation("Investment Basics", "Start investing with confidence and manage risk.",
                finance, david, "Beginner", 12,
                new() { "Asset classes", "Diversification", "Long-term strategy" },
                new() { "Portfolio Theory", "ETFs", "Risk" },
                new() { "None" }),

            MakeFormation("Crypto & Blockchain", "Understand blockchain technology and digital assets.",
                finance, david, "Intermediate", 20,
                new() { "How blockchains work", "Smart contracts", "Wallet security" },
                new() { "Ethereum", "Solidity", "Web3" },
                new() { "Finance basics" }),
        };

        db.Formations.AddRange(formations);

        await db.SaveChangesAsync();
    }

    /// <summary>
    /// True if the DB has the newer auth/video columns AND real (GUID) Anam avatar ids.
    /// Returns false for an older DB so it is recreated + reseeded once.
    /// </summary>
    private static async Task<bool> SchemaIsCurrentAsync(AppDbContext db)
    {
        try
        {
            await db.Users.Select(u => new { u.PasswordHash, u.IsAdmin }).FirstOrDefaultAsync();
            var f = await db.Formateurs.Select(x => new { x.AvatarId, x.AvatarVideoUrl }).FirstOrDefaultAsync();
            // Old seed used placeholder ids ("anam-avatar-alice"); real Anam ids are GUIDs.
            if (f is not null && !Guid.TryParse(f.AvatarId, out _))
                return false;
            return true;
        }
        catch
        {
            return false;
        }
    }
}

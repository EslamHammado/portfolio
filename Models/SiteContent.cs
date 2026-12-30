namespace EslamHammado.Models
{
    public record Project(string Name, string Kind, string Dates, string Summary, string[] Points);
    public record SkillGroup(string Name, string[] Items);
    public record Pair(string Name, string Detail);

    /// <summary>All the text on the site. Edit the English and Arabic versions here.</summary>
    public class SiteContent
    {
        public const string Email = "islamhmmado10@gmail.com";
        public const string GitHub = "https://github.com/EslamHammado";
        public const string LinkedIn = "https://www.linkedin.com/in/eslam-hmmado-9a97ba2b3/";
        public static readonly string[] Stack =
            ["C#", "ASP.NET Core", "SQL Server", "Entity Framework Core", "REST APIs", "ASP.NET Identity", "Stripe API", "JavaScript", "Flutter", "Python", "Java", "Git"];

        public required string Lang { get; init; }
        public required string Dir { get; init; }
        public required string OtherLang { get; init; }
        public required string OtherLabel { get; init; }
        public required string OtherUrl { get; init; }
        public required string Skip { get; init; }
        public required string NavAbout { get; init; }
        public required string NavWork { get; init; }
        public required string NavSkills { get; init; }
        public required string NavContact { get; init; }
        public required string Available { get; init; }
        public required string KuwaitTime { get; init; }

        public required string Name { get; init; }
        public required string Title { get; init; }
        public required string Tagline { get; init; }
        public required string Description { get; init; }
        public required string EmailMe { get; init; }
        public required string SeeWork { get; init; }

        public required string ChatHeading { get; init; }
        public required string[] ChatLines { get; init; }
        public required string ChatPrompt { get; init; }
        public required Pair[] Questions { get; init; }

        public required string AboutHeading { get; init; }
        public required string AboutText { get; init; }
        public required string PhotoAlt { get; init; }
        public required string Statement { get; init; }

        public required string WorkHeading { get; init; }
        public required string DrawingNote { get; init; }
        public required Project Travel { get; init; }
        public required Project Villa { get; init; }
        public required Project Child { get; init; }

        public required string StudyHeading { get; init; }
        public required Pair Degree { get; init; }
        public required Pair DatabaseCertificate { get; init; }
        public required Pair ArchitectureCertificate { get; init; }
        public required Pair Languages { get; init; }

        public required string SkillsHeading { get; init; }
        public required SkillGroup[] Skills { get; init; }
        public required string ContactHeading { get; init; }

        public static readonly SiteContent English = new()
        {
            Lang = "en", Dir = "ltr", OtherLang = "ar", OtherLabel = "العربية", OtherUrl = "~/ar",
            Skip = "Skip to content",
            NavAbout = "About", NavWork = "Work", NavSkills = "Skills", NavContact = "Contact",
            Available = "Available now", KuwaitTime = "Kuwait time",
            Name = "Eslam Hammado",
            Title = "Computer engineer and .NET developer, Kuwait",
            Tagline = "I build what runs behind the screen.",
            Description = "Eslam Hammado is a Computer Engineering graduate and backend .NET developer in Kuwait.",
            EmailMe = "Email me", SeeWork = "See my work",
            ChatHeading = "Let's talk for a minute",
            ChatLines =
            [
                "Hi, I'm Eslam.",
                "When you book a trip or a room, you see the screen. I build what happens after you press the button.",
                "I've done that on a live travel platform and a hotel and villa management system."
            ],
            ChatPrompt = "Ask me something:",
            Questions =
            [
                new("Are you available?", "Yes. I'm in Kuwait and I can start immediately."),
                new("What role do you want?", "A junior backend or .NET role, in a team where I can keep learning and ship real work."),
                new("Do you only do backend?", "Mostly, but I step into front-end work whenever a feature needs it. My graduation project was a Flutter mobile app."),
                new("Which languages do you speak?", "Arabic is my first language, I'm fluent in English, and I speak conversational Turkish.")
            ],
            AboutHeading = "Born in Kuwait, trained in Türkiye, back to build.",
            AboutText = "I studied Computer Engineering at Karabük University and graduated in June 2026. I write clean, secure services in C# and SQL Server, and I pick up new APIs quickly.",
            PhotoAlt = "Portrait of Eslam Hammado",
            Statement = "The part you never see is the part I care about most.",
            WorkHeading = "Things I've worked on",
            DrawingNote = "The pictures are drawings, not screenshots.",
            Travel = new("eBookTravel", "Backend Developer, part-time", "January to June 2026",
                "An online travel platform that sells eSIM packages. I connected its backend to multiple eSIM providers.",
                [
                    "Buying, cancelling and managing packages, from start to finish",
                    "Reusable modules that let the team add new providers",
                    "Failure handling for each provider, so orders stay reliable"
                ]),
            Villa = new("Villa Management System", "Web Development Intern, PAL4IT Teknoloji, Istanbul", "July to August 2025",
                "A booking and management system in ASP.NET Core MVC. I built its core modules as part of an agile team.",
                [
                    "Bookings, sign-in and role-based access",
                    "Online payments with Stripe",
                    "Database schema and data layer, designed with senior developers"
                ]),
            Child = new("AI Child Monitoring System", "Graduation project, Karabük University", "2026",
                "A Flutter mobile app that helps parents follow their child's wellbeing.",
                [
                    "Combines facial recognition and contextual analysis",
                    "Detects stress using smartwatch data",
                    "Parent dashboard with real-time activity and remote device control"
                ]),
            StudyHeading = "What I studied",
            Degree = new("B.Sc. Computer Engineering", "Karabük University, Türkiye. June 2026."),
            DatabaseCertificate = new("Database design and SQL", "Certificate: Database Design and Database Programming with SQL"),
            ArchitectureCertificate = new("Clean Architecture", "Certificate: Clean Architecture in .NET Core MVC, Complete Guide"),
            Languages = new("Three languages", "Arabic (native), English (fluent), Turkish (conversational)"),
            SkillsHeading = "What I work with",
            Skills =
            [
                new("Backend", ["C#", "ASP.NET Core MVC", "Entity Framework Core", "ASP.NET Identity", "REST APIs"]),
                new("Data", ["SQL Server", "SQL", "Schema design"]),
                new("Integrations", ["Stripe API", "eSIM provider APIs", "Third-party REST APIs"]),
                new("Also", ["JavaScript", "HTML and CSS", "Java", "Python", "Flutter", "Git and GitHub", "Agile"])
            ],
            ContactHeading = "Let's build something."
        };

        public static readonly SiteContent Arabic = new()
        {
            Lang = "ar", Dir = "rtl", OtherLang = "en", OtherLabel = "English", OtherUrl = "~/",
            Skip = "انتقل إلى المحتوى",
            NavAbout = "نبذة", NavWork = "الأعمال", NavSkills = "المهارات", NavContact = "التواصل",
            Available = "متاح الآن", KuwaitTime = "بتوقيت الكويت",
            Name = "إسلام حمادو",
            Title = "مهندس حاسوب ومطوّر ‎.NET في الكويت",
            Tagline = "أبني ما يعمل خلف الشاشة.",
            Description = "إسلام حمادو، خريج هندسة حاسوب ومطوّر ‎.NET للأنظمة الخلفية في الكويت.",
            EmailMe = "راسلني", SeeWork = "شاهد أعمالي",
            ChatHeading = "لنتحدث دقيقة",
            ChatLines =
            [
                "مرحباً، أنا إسلام.",
                "عندما تحجز رحلة أو غرفة، ترى الشاشة فقط. أنا أبني ما يحدث بعد أن تضغط الزر.",
                "عملت على ذلك في منصة سفر عاملة وفي نظام لإدارة الفنادق والفلل."
            ],
            ChatPrompt = "اسألني:",
            Questions =
            [
                new("هل أنت متاح للعمل؟", "نعم. أنا في الكويت وجاهز للمباشرة فوراً."),
                new("ما الوظيفة التي تبحث عنها؟", "وظيفة مطوّر Backend أو ‎.NET مبتدئ، ضمن فريق أواصل فيه التعلّم وأنجز عملاً حقيقياً."),
                new("هل تعمل على الأنظمة الخلفية فقط؟", "في الغالب، لكنني أعمل على الواجهة الأمامية متى احتاجت الميزة ذلك. ومشروع تخرجي كان تطبيق جوال باستخدام Flutter."),
                new("ما اللغات التي تتحدثها؟", "العربية لغتي الأم، وأتحدث الإنجليزية بطلاقة، والتركية بمستوى المحادثة.")
            ],
            AboutHeading = "وُلدت في الكويت، ودرست في تركيا، وعدت لأبني.",
            AboutText = "درست هندسة الحاسوب في جامعة كارابوك وتخرجت في يونيو 2026. أكتب خدمات نظيفة وآمنة باستخدام C#‎ وSQL Server، وأتعلّم الواجهات البرمجية الجديدة بسرعة.",
            PhotoAlt = "صورة إسلام حمادو",
            Statement = "الجزء الذي لا تراه هو أكثر جزء أهتم به.",
            WorkHeading = "أعمال شاركت فيها",
            DrawingNote = "الصور رسوم توضيحية وليست لقطات شاشة.",
            Travel = new("eBookTravel", "مطوّر Backend، دوام جزئي", "يناير إلى يونيو 2026",
                "منصة سفر إلكترونية تبيع باقات eSIM. ربطت نظامها الخلفي بعدة مزوّدي eSIM.",
                [
                    "شراء الباقات وإلغاؤها وإدارتها من البداية إلى النهاية",
                    "وحدات قابلة لإعادة الاستخدام تتيح للفريق إضافة مزوّدين جدد",
                    "معالجة حالات الفشل لدى كل مزوّد لتبقى الطلبات موثوقة"
                ]),
            Villa = new("نظام إدارة الفلل", "متدرّب تطوير ويب، PAL4IT Teknoloji، إسطنبول", "يوليو إلى أغسطس 2025",
                "نظام حجز وإدارة باستخدام ASP.NET Core MVC. بنيت وحداته الأساسية ضمن فريق يعمل بمنهجية Agile.",
                [
                    "الحجوزات وتسجيل الدخول والصلاحيات حسب الأدوار",
                    "الدفع الإلكتروني عبر Stripe",
                    "مخطط قاعدة البيانات وطبقة البيانات، بالتعاون مع مطوّرين كبار"
                ]),
            Child = new("نظام مراقبة الأطفال بالذكاء الاصطناعي", "مشروع التخرج، جامعة كارابوك", "2026",
                "تطبيق جوال باستخدام Flutter يساعد الأهل على متابعة سلامة طفلهم.",
                [
                    "يجمع بين التعرّف على الوجه وتحليل السياق",
                    "يكشف التوتر من بيانات الساعة الذكية",
                    "لوحة للوالدين لمتابعة النشاط لحظياً والتحكم بالجهاز عن بُعد"
                ]),
            StudyHeading = "ما درسته",
            Degree = new("بكالوريوس هندسة الحاسوب", "جامعة كارابوك، تركيا. يونيو 2026."),
            DatabaseCertificate = new("تصميم قواعد البيانات وSQL", "شهادة: Database Design and Database Programming with SQL"),
            ArchitectureCertificate = new("Clean Architecture", "شهادة: Clean Architecture in .NET Core MVC, Complete Guide"),
            Languages = new("ثلاث لغات", "العربية (اللغة الأم)، الإنجليزية (بطلاقة)، التركية (محادثة)"),
            SkillsHeading = "ما أعمل به",
            Skills =
            [
                new("الأنظمة الخلفية", ["C#", "ASP.NET Core MVC", "Entity Framework Core", "ASP.NET Identity", "REST APIs"]),
                new("قواعد البيانات", ["SQL Server", "SQL", "Schema design"]),
                new("التكاملات", ["Stripe API", "eSIM provider APIs", "Third-party REST APIs"]),
                new("مهارات إضافية", ["JavaScript", "HTML / CSS", "Java", "Python", "Flutter", "Git / GitHub", "Agile"])
            ],
            ContactHeading = "لنبنِ شيئاً معاً."
        };
    }
}

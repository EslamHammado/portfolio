namespace EslamHammado.Models
{
    public record Project(string Name, string Kind, string Dates, string Summary, string[] Points);
    /// <summary>A switch in the booking demo. Fails is what the visitor can pick to make that step stop.</summary>
    public record Choice(string Key, string Label, string Works, string Fails);
    /// <summary>One step of the booking demo. Key links it to the Choice that can stop it, if there is one.</summary>
    public record Step(string Title, string Text, string Experience, string[] Skills, string Key = "", string Code = "", string Stopped = "");
    public record Pair(string Name, string Detail);

    /// <summary>All the text on the site. Edit the English and Arabic versions here.</summary>
    public class SiteContent
    {
        public const string Email = "islamhmmado10@gmail.com";
        public const string GitHub = "https://github.com/EslamHammado";
        public const string LinkedIn = "https://www.linkedin.com/in/eslam-hmmado-9a97ba2b3/";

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

        public required string Name { get; init; }
        public required string Title { get; init; }
        public required string Intro { get; init; }
        public required string Description { get; init; }
        public required string EmailMe { get; init; }
        public required Pair[] Facts { get; init; }

        public required string QuestionsHeading { get; init; }
        public required Pair[] Questions { get; init; }

        public required string AboutHeading { get; init; }
        public required string AboutText { get; init; }
        public required string PhotoAlt { get; init; }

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
        public required string SkillsIntro { get; init; }
        public required Choice[] Choices { get; init; }
        public required string Run { get; init; }
        public required string RunNote { get; init; }
        public required string Ready { get; init; }
        public required string Done { get; init; }
        public required string Passed { get; init; }
        public required string StoppedHere { get; init; }
        public required string NotReached { get; init; }
        public required Step[] Steps { get; init; }
        public required string AlsoHeading { get; init; }
        public required string[] AlsoSkills { get; init; }

        public required string ContactHeading { get; init; }
        public required string CopyEmail { get; init; }
        public required string Copied { get; init; }

        public static readonly SiteContent English = new()
        {
            Lang = "en", Dir = "ltr", OtherLang = "ar", OtherLabel = "العربية", OtherUrl = "~/ar",
            Skip = "Skip to content",
            NavAbout = "About", NavWork = "Work", NavSkills = "Skills", NavContact = "Contact",
            Name = "Eslam Hammado",
            Title = "Computer engineer and .NET developer, Kuwait",
            Intro = "When you book a trip or a room, you see the screen. I build what happens after you press the button.",
            Description = "Eslam Hammado is a Computer Engineering graduate and backend .NET developer in Kuwait.",
            EmailMe = "Email me",
            Facts =
            [
                new("Looking for", "A junior backend or .NET role"),
                new("Available", "Now, in Kuwait"),
                new("Degree", "B.Sc. Computer Engineering, 2026"),
                new("Languages", "Arabic, English, Turkish")
            ],
            QuestionsHeading = "Common questions",
            Questions =
            [
                new("Are you available?", "Yes. I'm in Kuwait and I can start immediately."),
                new("What role do you want?", "A junior backend or .NET role, in a team where I can keep learning and ship real work."),
                new("Do you only do backend?", "Mostly, but I step into front-end work whenever a feature needs it. My graduation project was a Flutter mobile app."),
                new("Which languages do you speak?", "Arabic is my first language, I'm fluent in English, and I speak conversational Turkish.")
            ],
            AboutHeading = "Born in Kuwait, trained in Türkiye, back to build",
            AboutText = "I studied Computer Engineering at Karabük University and graduated in June 2026. I write clean, secure services in C# and SQL Server, and I pick up new APIs quickly.",
            PhotoAlt = "Portrait of Eslam Hammado",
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
            SkillsIntro = "Book a hotel room with an eSIM for the trip, and see which skill handles each step. Change an answer to see where the booking stops.",
            Choices =
            [
                new("guest", "Guest", "Signed in", "Not signed in"),
                new("room", "Room", "Free", "Taken"),
                new("card", "Card", "Accepted", "Declined"),
                new("provider", "eSIM provider", "Answers", "No answer")
            ],
            Run = "Book the room",
            RunNote = "A simulation in your browser. Nothing is booked or charged.",
            Ready = "Your result will show here.",
            Done = "The room is booked, the payment went through and the eSIM is on its way.",
            Passed = "Done", StoppedHere = "Stopped here", NotReached = "Not reached",
            Steps =
            [
                new("You press the button", "The page collects your dates and sends the request.",
                    "I step into front-end work whenever a feature needs it.",
                    ["JavaScript", "HTML and CSS"]),
                new("The request arrives", "The server checks the input and decides which code should run.",
                    "I built the core modules of the Villa Management System this way.",
                    ["C#", "ASP.NET Core MVC", "REST APIs"]),
                new("Who is asking?", "The system confirms who you are and what your role lets you do.",
                    "I built sign-in and role-based access for the Villa Management System.",
                    ["ASP.NET Identity"], "guest", "401 Unauthorized", "You aren't signed in, so the request stops before it touches any data."),
                new("Is the room free?", "The database checks the dates and holds the room for you.",
                    "I designed a booking schema and data layer with senior developers.",
                    ["Entity Framework Core", "SQL Server", "SQL", "Schema design"], "room", "409 Conflict", "Someone already has these dates, so the booking stops before any payment."),
                new("Payment", "The card is charged through a payment service.",
                    "I added online payments to the Villa Management System.",
                    ["Stripe API"], "card", "402 Payment Required", "The card was declined, so the room is released for other guests."),
                new("The eSIM order", "The order goes to an outside company, which may be slow or fail.",
                    "I connected eBookTravel to multiple eSIM providers and handled failures for each one.",
                    ["eSIM provider APIs", "Third-party REST APIs"], "provider", "202 Accepted", "The provider didn't answer. Your room stays booked, and the eSIM order is kept to try again.")
            ],
            AlsoHeading = "I also work with",
            AlsoSkills = ["Java", "Python", "Flutter", "Git and GitHub", "Agile"],
            ContactHeading = "Let's build something",
            CopyEmail = "Copy email", Copied = "Copied"
        };

        public static readonly SiteContent Arabic = new()
        {
            Lang = "ar", Dir = "rtl", OtherLang = "en", OtherLabel = "English", OtherUrl = "~/",
            Skip = "انتقل إلى المحتوى",
            NavAbout = "نبذة", NavWork = "الأعمال", NavSkills = "المهارات", NavContact = "التواصل",
            Name = "إسلام حمادو",
            Title = "مهندس حاسوب ومطوّر ‎.NET في الكويت",
            Intro = "عندما تحجز رحلة أو غرفة، ترى الشاشة فقط. أنا أطوّر ما يحدث بعد أن تضغط الزر.",
            Description = "إسلام حمادو، خريج هندسة حاسوب ومطوّر ‎.NET للأنظمة الخلفية في الكويت.",
            EmailMe = "راسلني",
            Facts =
            [
                new("أبحث عن", "وظيفة مطوّر Backend أو ‎.NET مبتدئ"),
                new("متاح", "الآن، في الكويت"),
                new("الشهادة", "بكالوريوس هندسة الحاسوب، 2026"),
                new("اللغات", "العربية، الإنجليزية، التركية")
            ],
            QuestionsHeading = "أسئلة شائعة",
            Questions =
            [
                new("هل أنت متاح للعمل؟", "نعم. أنا في الكويت وجاهز للمباشرة فوراً."),
                new("ما الوظيفة التي تبحث عنها؟", "وظيفة مطوّر Backend أو ‎.NET مبتدئ، ضمن فريق أواصل فيه التعلّم وأنجز عملاً حقيقياً."),
                new("هل تعمل على الأنظمة الخلفية فقط؟", "في الغالب، لكنني أعمل على الواجهة الأمامية متى احتاجت الميزة ذلك. ومشروع تخرجي كان تطبيق جوال باستخدام Flutter."),
                new("ما اللغات التي تتحدثها؟", "العربية لغتي الأم، وأتحدث الإنجليزية بطلاقة، والتركية بمستوى المحادثة.")
            ],
            AboutHeading = "وُلدت في الكويت، ودرست في تركيا، وعدت لأطوّر",
            AboutText = "درست هندسة الحاسوب في جامعة كارابوك وتخرجت في يونيو 2026. أكتب خدمات نظيفة وآمنة باستخدام C#‎ وSQL Server، وأتعلّم الواجهات البرمجية الجديدة بسرعة.",
            PhotoAlt = "صورة إسلام حمادو",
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
            SkillsIntro = "احجز غرفة فندق مع شريحة eSIM للرحلة، وشاهد المهارة التي تتولى كل خطوة. غيّر إحدى الإجابات لترى أين يتوقف الحجز.",
            Choices =
            [
                new("guest", "الضيف", "سجّل الدخول", "لم يسجّل الدخول"),
                new("room", "الغرفة", "متاحة", "محجوزة"),
                new("card", "البطاقة", "مقبولة", "مرفوضة"),
                new("provider", "مزوّد eSIM", "يستجيب", "لا يستجيب")
            ],
            Run = "احجز الغرفة",
            RunNote = "محاكاة داخل متصفحك. لا يوجد حجز أو دفع حقيقي.",
            Ready = "ستظهر النتيجة هنا.",
            Done = "حُجزت الغرفة، وتم الدفع، وشريحة eSIM في الطريق إليك.",
            Passed = "تمّت", StoppedHere = "توقّف هنا", NotReached = "لم يصل إليها",
            Steps =
            [
                new("تضغط الزر", "تجمع الصفحة تواريخك وترسل الطلب.",
                    "أعمل على الواجهة الأمامية متى احتاجت الميزة ذلك.",
                    ["JavaScript", "HTML / CSS"]),
                new("يصل الطلب", "يتحقق الخادم من البيانات ويقرر أي جزء من النظام يتولى الطلب.",
                    "بهذه الطريقة بنيت الوحدات الأساسية لنظام إدارة الفلل.",
                    ["C#", "ASP.NET Core MVC", "REST APIs"]),
                new("من صاحب الطلب؟", "يتأكد النظام من هويتك ومما يسمح لك به دورك.",
                    "بنيت تسجيل الدخول والصلاحيات حسب الأدوار في نظام إدارة الفلل.",
                    ["ASP.NET Identity"], "guest", "401 Unauthorized", "لم تسجّل الدخول، فيتوقف الطلب قبل أن يصل إلى أي بيانات."),
                new("هل الغرفة متاحة؟", "تتحقق قاعدة البيانات من التواريخ وتحجز لك الغرفة مؤقتاً.",
                    "صمّمت مخطط قاعدة بيانات للحجوزات وطبقة بياناتها مع مطوّرين كبار.",
                    ["Entity Framework Core", "SQL Server", "SQL", "Schema design"], "room", "409 Conflict", "هذه التواريخ محجوزة لضيف آخر، فيتوقف الحجز قبل أي عملية دفع."),
                new("الدفع", "يُخصم المبلغ من البطاقة عبر خدمة دفع.",
                    "أضفت الدفع الإلكتروني إلى نظام إدارة الفلل.",
                    ["Stripe API"], "card", "402 Payment Required", "رُفضت البطاقة، فتعود الغرفة متاحة للضيوف الآخرين."),
                new("طلب شريحة eSIM", "يذهب الطلب إلى شركة خارجية قد تتأخر أو تفشل.",
                    "ربطت eBookTravel بعدة مزوّدي eSIM وعالجت حالات الفشل لدى كل منهم.",
                    ["eSIM provider APIs", "Third-party REST APIs"], "provider", "202 Accepted", "لم يستجب المزوّد. تبقى غرفتك محجوزة، ويُحفظ طلب الشريحة لإعادة المحاولة.")
            ],
            AlsoHeading = "أعمل أيضاً باستخدام",
            AlsoSkills = ["Java", "Python", "Flutter", "Git / GitHub", "Agile"],
            ContactHeading = "لنطوّر شيئاً معاً",
            CopyEmail = "انسخ البريد", Copied = "تم النسخ"
        };
    }
}

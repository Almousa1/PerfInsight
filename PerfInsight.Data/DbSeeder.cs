using System.Security.Cryptography;
using PerfInsight.Data.Models;

namespace PerfInsight.Data;

public static class DbSeeder
{
    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256);
        byte[] hash = pbkdf2.GetBytes(32);
        byte[] hashBytes = new byte[48];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 32);
        return Convert.ToBase64String(hashBytes);
    }

    public static void SeedAll(PerfInsightContext context)
    {
        // 1. User Roles
        var roles = new List<tblUserRole>
        {
            new() { RoleName = "Employee", RoleNameAr = "موظف", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { RoleName = "Admin", RoleNameAr = "مدير النظام", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { RoleName = "Organization", RoleNameAr = "منظمة", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { RoleName = "Department", RoleNameAr = "قسم", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { RoleName = "Developer", RoleNameAr = "مطور", CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblUserRoles.AddRange(roles);
        context.SaveChanges();

        // 2. Statuses
        var statuses = new List<tblStatus>
        {
            new() { StatusName = "Draft", StatusNameAr = "مسودة", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Pending", StatusNameAr = "قيد الانتظار", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Active", StatusNameAr = "نشط", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Cancelled", StatusNameAr = "ملغي", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Completed", StatusNameAr = "مكتمل", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Under Review", StatusNameAr = "قيد المراجعة", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "Rejected", StatusNameAr = "مرفوض", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { StatusName = "On Hold", StatusNameAr = "معلق", CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblStatuses.AddRange(statuses);
        context.SaveChanges();

        var statusDraft = statuses[0].Id;
        var statusPending = statuses[1].Id;
        var statusActive = statuses[2].Id;
        var statusCancelled = statuses[3].Id;
        var statusCompleted = statuses[4].Id;
        var statusUnderReview = statuses[5].Id;
        var statusRejected = statuses[6].Id;
        var statusOnHold = statuses[7].Id;

        // 3. Priorities
        var priorities = new List<tblPriority>
        {
            new() { PriorityName = "Critical", PriorityNameAr = "حرج", PriorityLevel = 1, CreationDate = DateTime.Now.AddMonths(-12) },
            new() { PriorityName = "High", PriorityNameAr = "عالي", PriorityLevel = 2, CreationDate = DateTime.Now.AddMonths(-12) },
            new() { PriorityName = "Medium", PriorityNameAr = "متوسط", PriorityLevel = 3, CreationDate = DateTime.Now.AddMonths(-12) },
            new() { PriorityName = "Low", PriorityNameAr = "منخفض", PriorityLevel = 4, CreationDate = DateTime.Now.AddMonths(-12) },
            new() { PriorityName = "Optional", PriorityNameAr = "اختياري", PriorityLevel = 5, CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblPriorities.AddRange(priorities);
        context.SaveChanges();

        // 4. Competency Levels
        var compLevels = new List<tblCompetencyLevel>
        {
            new() { Name = "Beginner", NameAr = "مبتدئ", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { Name = "Intermediate", NameAr = "متوسط", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { Name = "Advanced", NameAr = "متقدم", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { Name = "Expert", NameAr = "خبير", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { Name = "Master", NameAr = "محترف", CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblCompetencyLevels.AddRange(compLevels);
        context.SaveChanges();

        // 5. Competencies
        var competencies = new List<tblCompetency>
        {
            new() { Name = "Project Management", NameAr = "إدارة المشاريع", Description = "Planning and executing projects", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Data Analysis", NameAr = "تحليل البيانات", Description = "Analyzing and interpreting data", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Communication", NameAr = "التواصل", Description = "Verbal and written communication skills", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Leadership", NameAr = "القيادة", Description = "Leading teams and mentoring", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Problem Solving", NameAr = "حل المشكلات", Description = "Analytical thinking and troubleshooting", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Technical Writing", NameAr = "الكتابة التقنية", Description = "Documentation and technical reports", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Teamwork", NameAr = "العمل الجماعي", Description = "Collaboration and team coordination", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Time Management", NameAr = "إدارة الوقت", Description = "Prioritizing tasks and meeting deadlines", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Customer Service", NameAr = "خدمة العملاء", Description = "Client relationship management", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Quality Assurance", NameAr = "ضمان الجودة", Description = "Ensuring quality standards", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Software Development", NameAr = "تطوير البرمجيات", Description = "Coding and software engineering", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Database Management", NameAr = "إدارة قواعد البيانات", Description = "Database design and administration", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Network Administration", NameAr = "إدارة الشبكات", Description = "Network setup and maintenance", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Cybersecurity", NameAr = "الأمن السيبراني", Description = "Information security practices", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Cloud Computing", NameAr = "الحوسبة السحابية", Description = "Cloud infrastructure and services", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Machine Learning", NameAr = "التعلم الآلي", Description = "ML algorithms and models", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Business Intelligence", NameAr = "الذكاء التجاري", Description = "BI tools and reporting", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Financial Analysis", NameAr = "التحليل المالي", Description = "Financial reporting and analysis", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Marketing", NameAr = "التسويق", Description = "Marketing strategies and campaigns", CreationDate = DateTime.Now.AddMonths(-11) },
            new() { Name = "Human Resources", NameAr = "الموارد البشرية", Description = "HR management and recruitment", CreationDate = DateTime.Now.AddMonths(-11) },
        };
        context.tblCompetencies.AddRange(competencies);
        context.SaveChanges();

        // 6. Evaluation Categories
        var evalCategories = new List<tblEvaluationCategory>
        {
            new() { CategoryName = "Quarterly Review", CategoryNameAr = "مراجعة ربع سنوية", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Annual Review", CategoryNameAr = "مراجعة سنوية", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Project-Based", CategoryNameAr = "قائم على المشاريع", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Probation Review", CategoryNameAr = "مراجعة فترة التجربة", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Promotion Review", CategoryNameAr = "مراجعة الترقية", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Skills Assessment", CategoryNameAr = "تقييم المهارات", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "Performance Improvement", CategoryNameAr = "تحسين الأداء", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { CategoryName = "360 Feedback", CategoryNameAr = "ملاحظات 360", CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblEvaluationCategories.AddRange(evalCategories);
        context.SaveChanges();

        // 7. Departments
        var departments = new List<tblDepartment>
        {
            new() { DeptName = "Information Technology", DeptNameAr = "تقنية المعلومات", DeptCode = "IT", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Human Resources", DeptNameAr = "الموارد البشرية", DeptCode = "HR", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Finance", DeptNameAr = "المالية", DeptCode = "FIN", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Marketing", DeptNameAr = "التسويق", DeptCode = "MKT", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Operations", DeptNameAr = "العمليات", DeptCode = "OPS", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Sales", DeptNameAr = "المبيعات", DeptCode = "SLS", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Customer Support", DeptNameAr = "دعم العملاء", DeptCode = "SUP", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Research and Development", DeptNameAr = "البحث والتطوير", DeptCode = "RND", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Quality Assurance", DeptNameAr = "ضمان الجودة", DeptCode = "QA", CreationDate = DateTime.Now.AddMonths(-12) },
            new() { DeptName = "Legal", DeptNameAr = "الشؤون القانونية", DeptCode = "LEG", CreationDate = DateTime.Now.AddMonths(-12) },
        };
        context.tblDepartments.AddRange(departments);
        context.SaveChanges();

        // 8. Job Titles
        var jobTitles = new List<tblJobTitle>();
        var titleData = new (string En, string Ar, string Code, int DeptIdx)[]
        {
            ("Software Engineer", "مهندس برمجيات", "SE01", 0),
            ("Senior Developer", "مطور أول", "SD01", 0),
            ("IT Manager", "مدير تقنية المعلومات", "ITM", 0),
            ("System Administrator", "مدير نظم", "SA01", 0),
            ("Data Analyst", "محلل بيانات", "DA01", 0),
            ("HR Specialist", "أخصائي موارد بشرية", "HR01", 1),
            ("HR Manager", "مدير الموارد البشرية", "HRM", 1),
            ("Recruiter", "مسؤول توظيف", "RC01", 1),
            ("Financial Analyst", "محلل مالي", "FA01", 2),
            ("Accountant", "محاسب", "AC01", 2),
            ("Finance Manager", "مدير المالية", "FM01", 2),
            ("Marketing Specialist", "أخصائي تسويق", "MS01", 3),
            ("Marketing Manager", "مدير التسويق", "MM01", 3),
            ("Content Creator", "منشئ محتوى", "CC01", 3),
            ("Operations Manager", "مدير العمليات", "OM01", 4),
            ("Logistics Coordinator", "منسق لوجستي", "LC01", 4),
            ("Sales Representative", "مندوب مبيعات", "SR01", 5),
            ("Sales Manager", "مدير المبيعات", "SM01", 5),
            ("Account Manager", "مدير حسابات", "AM01", 5),
            ("Support Agent", "_AGENT دعم", "SP01", 6),
            ("Support Manager", "مدير الدعم", "SPTM", 6),
            ("Research Scientist", "باحث علمي", "RS01", 7),
            ("R&D Manager", "مدير البحث والتطوير", "RDM", 7),
            ("QA Engineer", "مهندس جودة", "QA01", 8),
            ("QA Manager", "مدير ضمان الجودة", "QAM", 8),
            ("Legal Counsel", "مستشار قانوني", "LC02", 9),
            ("Compliance Officer", "مسؤول امتثال", "CO01", 9),
        };
        for (int i = 0; i < titleData.Length; i++)
        {
            jobTitles.Add(new tblJobTitle
            {
                TitleName = titleData[i].En,
                TitleNameAr = titleData[i].Ar,
                TitleCode = titleData[i].Code,
                DepartmentId = departments[titleData[i].DeptIdx].Id,
                CreationDate = DateTime.Now.AddMonths(-11).AddDays(i),
            });
        }
        context.tblJobTitles.AddRange(jobTitles);
        context.SaveChanges();

        // 9. Directory Users (150 users)
        var firstNamesEn = new[] { "Ahmed", "Mohammed", "Ali", "Omar", "Khalid", "Faisal", "Abdullah", "Sultan", "Nasser", "Turki", "Sara", "Fatima", "Noura", "Huda", "Aisha", "Lina", "Reem", "Mona", "Amal", "Layla" };
        var firstNamesAr = new[] { "أحمد", "محمد", "علي", "عمر", "خالد", "فيصل", "عبدالله", "سلطان", "ناصر", "تركي", "سارة", "فاطمة", "نورة", "هدى", "عائشة", "لينا", "ريم", "منى", "أمل", "ليلى" };
        var lastNamesEn = new[] { "Al-Saud", "Al-Otaibi", "Al-Ghamdi", "Al-Harbi", "Al-Shammari", "Al-Dosari", "Al-Qahtani", "Al-Mutairi", "Al-Zahrani", "Al-Subaie", "Al-Balawi", "Al-Juhani", "Al-Thani", "Al-Rashidi", "Al-Amri" };
        var lastNamesAr = new[] { "السعود", "العتيبي", "الغامدي", "الحربي", "الشمري", "الDosari", "القحطاني", "المطيري", "الزهراني", "الSubaie", "الBalawi", "الجوحاني", "الThani", "الرشيدي", "العمري" };
        var userTypes = new[] { "Employee", "Employee", "Employee", "Employee", "Guest", "Guest" };

        var dirUsers = new List<tblPerfInsightUser>();
        var rand = new Random(42);
        var basePwd = HashPassword("Password123!");

        for (int i = 0; i < 150; i++)
        {
            var fnIdx = rand.Next(firstNamesEn.Length);
            var lnIdx = rand.Next(lastNamesEn.Length);
            var dept = departments[rand.Next(departments.Count)];
            var jTitle = jobTitles[rand.Next(jobTitles.Count)];
            dirUsers.Add(new tblPerfInsightUser
            {
                Email = $"{firstNamesEn[fnIdx].ToLower()}.{lastNamesEn[lnIdx].ToLower()}{i}@company.com",
                Password = basePwd,
                Phone = $"+9665{rand.Next(10000000, 99999999)}",
                Name = $"{firstNamesEn[fnIdx]} {lastNamesEn[lnIdx]}",
                NameAr = $"{firstNamesAr[fnIdx]} {lastNamesAr[lnIdx]}",
                DepartmentCode = dept.DeptCode,
                DepartmentName = dept.DeptName,
                JobTitleCode = jTitle.TitleCode,
                JobTitleName = jTitle.TitleName,
                EmployeeId = $"EMP{i + 1:D4}",
                UserType = userTypes[rand.Next(userTypes.Length)],
                NationalId = $"1{rand.Next(100000000, 999999999)}",
                CreationDate = DateTime.Now.AddMonths(-11).AddDays(rand.Next(300)),
            });
        }
        context.tblPerfInsightUsers.AddRange(dirUsers);
        context.SaveChanges();

        // Add developer directory user
        var devUser = new tblPerfInsightUser
        {
            Email = "dev@perfinsight.com",
            Password = basePwd,
            Phone = "+966500000001",
            Name = "System Developer",
            NameAr = "مطور النظام",
            DepartmentCode = "IT",
            DepartmentName = "Information Technology",
            JobTitleCode = "SE01",
            JobTitleName = "Software Engineer",
            EmployeeId = "DEV001",
            UserType = "Developer",
            NationalId = "1000000001",
            CreationDate = DateTime.Now.AddMonths(-12),
        };
        context.tblPerfInsightUsers.Add(devUser);
        context.SaveChanges();

        // Add admin directory users
        for (int i = 0; i < 5; i++)
        {
            var adminUser = new tblPerfInsightUser
            {
                Email = $"admin{i + 1}@perfinsight.com",
                Password = basePwd,
                Phone = $"+9665000000{i + 10}",
                Name = $"Admin User {i + 1}",
                NameAr = $"مدير النظام {i + 1}",
                DepartmentCode = "IT",
                DepartmentName = "Information Technology",
                JobTitleCode = "ITM",
                JobTitleName = "IT Manager",
                EmployeeId = $"ADM{i + 1:D3}",
                UserType = "Admin",
                NationalId = $"10000000{i + 10}",
                CreationDate = DateTime.Now.AddMonths(-12).AddDays(i),
            };
            context.tblPerfInsightUsers.Add(adminUser);
        }
        context.SaveChanges();

        // Add organization directory users
        for (int i = 0; i < 15; i++)
        {
            var orgDirUser = new tblPerfInsightUser
            {
                Email = $"org{i + 1}@perfinsight.com",
                Password = basePwd,
                Phone = $"+966500000{i + 100}",
                Name = $"Org User {i + 1}",
                NameAr = $"مستخدم المنظمة {i + 1}",
                DepartmentCode = "MKT",
                DepartmentName = "Marketing",
                JobTitleCode = "MM01",
                JobTitleName = "Marketing Manager",
                EmployeeId = $"ORG{i + 1:D3}",
                UserType = "Organization",
                NationalId = $"1000000{i + 100}",
                CreationDate = DateTime.Now.AddMonths(-10).AddDays(i),
            };
            context.tblPerfInsightUsers.Add(orgDirUser);
        }
        context.SaveChanges();

        // Add department directory users
        for (int i = 0; i < 10; i++)
        {
            var deptDirUser = new tblPerfInsightUser
            {
                Email = $"dept{i + 1}@perfinsight.com",
                Password = basePwd,
                Phone = $"+966500000{i + 200}",
                Name = $"Dept User {i + 1}",
                NameAr = $"مستخدم القسم {i + 1}",
                DepartmentCode = departments[i % departments.Count].DeptCode,
                DepartmentName = departments[i % departments.Count].DeptName,
                JobTitleCode = "HRM",
                JobTitleName = "HR Manager",
                EmployeeId = $"DEPT{i + 1:D3}",
                UserType = "Department",
                NationalId = $"1000000{i + 200}",
                CreationDate = DateTime.Now.AddMonths(-8).AddDays(i),
            };
            context.tblPerfInsightUsers.Add(deptDirUser);
        }
        context.SaveChanges();

        // 10. Organizations (30)
        var orgNames = new (string En, string Ar, string Industry)[]
        {
            ("Saudi Aramco", "أرامكو السعودية", "Energy"),
            ("SABIC", "سابك", "Petrochemicals"),
            ("STC Group", "مجموعة الاتصالات", "Telecommunications"),
            ("Al Rajhi Bank", "مصرف الراجحي", "Banking"),
            ("Saudi National Bank", "البنك الأهلي السعودي", "Banking"),
            ("Ma'aden", "معادن", "Mining"),
            ("ACWA Power", "أكوا باور", "Energy"),
            ("Jarir Marketing", "مكتبة جرير", "Retail"),
            ("Almarai", "المراعي", "Food & Beverage"),
            ("Savola Group", "مجموعة صافولا", "Food & Beverage"),
            ("Mobily", "موبايلي", "Telecommunications"),
            ("Zain KSA", "زين السعودية", "Telecommunications"),
            ("Panda Retail", "باندا للتجزئة", "Retail"),
            ("Dr. Sulaiman Al Habib", "د. سليمان الحبيب", "Healthcare"),
            ("NUPCO", "نوبكو", "Healthcare Supply"),
            ("Elm Company", "شركة علم", "Technology"),
            ("Tawal", "تواجد", "Infrastructure"),
            ("NEOM", "نيوم", "Development"),
            ("The Red Sea", "البحر الأحمر", "Tourism"),
            ("ROSHN", "روشن", "Real Estate"),
            ("Lucid Motors", "لوسيد موتورز", "Automotive"),
            ("Ceer Motors", "سير موتورز", "Automotive"),
            ("KAFD", "KAFD", "Real Estate"),
            ("Saudi Airlines", "الخطوط الجوية السعودية", "Aviation"),
            ("Bahri", "بahri", "Shipping"),
            ("Tadawul", "تداول", "Financial Services"),
            ("SALIC", "SALIC", "Agriculture"),
            ("Misk Foundation", "مؤسسة مisk", "Education"),
            ("KAUST", "KAUST", "Education"),
            ("KFUPM", "KFUPM", "Education"),
        };

        var orgs = new List<tblOrganization>();
        for (int i = 0; i < orgNames.Length; i++)
        {
            orgs.Add(new tblOrganization
            {
                OrgName = orgNames[i].En,
                OrgNameAr = orgNames[i].Ar,
                BusinessNumber = $"CR{rand.Next(100000, 999999)}",
                Industry = orgNames[i].Industry,
                Address = $"Riyadh, District {rand.Next(1, 20)}, Street {rand.Next(1, 100)}",
                Website = $"https://www.{orgNames[i].En.ToLower().Replace(" ", "").Replace("'", "")}.com.sa",
                LogoUrl = $"/imgs/logos/org{i + 1}.png",
                Approved = rand.Next(10) > 2,
                CreationDate = DateTime.Now.AddMonths(-10).AddDays(rand.Next(200)),
            });
        }
        context.tblOrganizations.AddRange(orgs);
        context.SaveChanges();

        // 11. System Users (40)
        var sysUsers = new List<tblSystemUser>();
        // Create Admin system users
        for (int i = 0; i < 5; i++)
        {
            sysUsers.Add(new tblSystemUser
            {
                Email = $"admin{i + 1}@perfinsight.com",
                Phone = $"+9665000000{i + 10}",
                Name = $"Admin User {i + 1}",
                NameAr = $"مدير النظام {i + 1}",
                UserRoleId = roles[1].Id,
                UserType = "Admin",
                CreationDate = DateTime.Now.AddMonths(-11).AddDays(i),
            });
        }
        // Create Developer
        sysUsers.Add(new tblSystemUser
        {
            Email = "dev@perfinsight.com", Phone = "+966500000001", Name = "System Developer", NameAr = "مطور النظام",
            UserRoleId = roles[4].Id, UserType = "Developer",
            CreationDate = DateTime.Now.AddMonths(-12),
        });
        // Create Organization users
        for (int i = 0; i < 15; i++)
        {
            var org = orgs[i % orgs.Count];
            sysUsers.Add(new tblSystemUser
            {
                Email = $"org{i + 1}@perfinsight.com",
                Phone = $"+966500000{i + 100}",
                Name = $"Org User {i + 1}",
                NameAr = $"مستخدم المنظمة {i + 1}",
                UserRoleId = roles[2].Id, OrganizationId = org.Id,
                UserType = "Organization",
                CreationDate = DateTime.Now.AddMonths(-9).AddDays(rand.Next(150)),
            });
        }
        // Create Department users
        for (int i = 0; i < 10; i++)
        {
            sysUsers.Add(new tblSystemUser
            {
                Email = $"dept{i + 1}@perfinsight.com",
                Phone = $"+966500000{i + 200}",
                Name = $"Dept User {i + 1}",
                NameAr = $"مستخدم القسم {i + 1}",
                UserRoleId = roles[3].Id, DepartmentId = departments[i % departments.Count].Id,
                UserType = "Department",
                CreationDate = DateTime.Now.AddMonths(-8).AddDays(rand.Next(120)),
            });
        }
        context.tblSystemUsers.AddRange(sysUsers);
        context.SaveChanges();

        // 12. Employees (100)
        var employees = new List<tblEmployee>();
        for (int i = 0; i < 100; i++)
        {
            var d = dirUsers[20 + i];
            var dept = departments[i % departments.Count];
            var jTitle = jobTitles[i % jobTitles.Count];
            employees.Add(new tblEmployee
            {
                EmployeeCode = d.EmployeeId,
                JobTitleId = jTitle.Id,
                DepartmentId = dept.Id,
                Phone = d.Phone,
                Name = d.Name,
                NameAr = d.NameAr,
                CreationDate = DateTime.Now.AddMonths(-9).AddDays(rand.Next(200)),
            });
        }
        context.tblEmployees.AddRange(employees);
        context.SaveChanges();

        // 13. Employee Competencies (200)
        var empComps = new List<tblEmployeeCompetency>();
        for (int i = 0; i < 200; i++)
        {
            empComps.Add(new tblEmployeeCompetency
            {
                EmployeeId = employees[rand.Next(employees.Count)].Id,
                CompetencyId = competencies[rand.Next(competencies.Count)].Id,
                CompetencyLevelId = compLevels[rand.Next(compLevels.Count)].Id,
                CreationDate = DateTime.Now.AddMonths(-8).AddDays(rand.Next(180)),
            });
        }
        context.tblEmployeeCompetencies.AddRange(empComps);
        context.SaveChanges();

        // 14. Evaluation Periods (40)
        var evalPeriods = new List<tblEvaluationPeriod>();
        for (int i = 0; i < 40; i++)
        {
            var org = orgs[rand.Next(orgs.Count)];
            var cat = evalCategories[rand.Next(evalCategories.Count)];
            var startDate = DateTime.Now.AddMonths(-6).AddDays(rand.Next(300));
            evalPeriods.Add(new tblEvaluationPeriod
            {
                OrganizationId = org.Id,
                Title = $"{cat.CategoryName} - {startDate:MMM yyyy}",
                Description = $"Evaluation period for {cat.CategoryName.ToLower()} covering {startDate:MMMM yyyy}",
                DescriptionAr = $"فترة تقييم لـ {cat.CategoryNameAr} تغطي {startDate:MMMM yyyy}",
                EvaluationCategoryId = cat.Id,
                Deadline = startDate.AddDays(rand.Next(30, 90)),
                EndDate = startDate.AddDays(rand.Next(60, 120)),
                TotalWeight = 100,
                StatusId = i < 20 ? statusActive : (i < 30 ? statusCompleted : statusPending),
                PostedAt = startDate,
                CreatedBy = sysUsers[rand.Next(sysUsers.Count)].Id,
                CreationDate = startDate,
            });
        }
        context.tblEvaluationPeriods.AddRange(evalPeriods);
        context.SaveChanges();

        // 15. KPIs (150)
        var kpiTitles = new[]
        {
            "Quarterly Sales Target", "Customer Satisfaction Score", "Project Delivery On-Time",
            "Code Review Completion", "Bug Resolution Time", "Training Hours Completed",
            "Revenue Growth", "Cost Reduction Initiative", "Process Improvement",
            "Team Productivity", "Client Retention Rate", "Innovation Index",
            "Compliance Score", "Safety Incidents", "Employee Engagement",
            "System Uptime", "Response Time SLA", "Documentation Quality",
            "Mentoring Sessions", "Cross-Team Collaboration"
        };
        var kpiTitlesAr = new[]
        {
            "هدف المبيعات الربعسنوي", "رضا العملاء", "التسليم في الوقت المحدد",
            "إكمال مراجعة الكود", "وقت حل الأخطاء", "ساعات التدريب المكتملة",
            "نمو الإيرادات", "مبادرة خفض التكاليف", "تحسين العمليات",
            "إنتاجية الفريق", "معدل الاحتفاظ بالعملاء", "مؤشر الابتكار",
            "درجة الامتثال", "حوادث السلامة", "مشاركة الموظفين",
            "وقت تشغيل النظام", "اتفاقية مستوى الاستجابة", "جودة التوثيق",
            "جلسات الإرشاد", "التعاون بين الفرق"
        };

        var kpis = new List<tblKPI>();
        for (int i = 0; i < 150; i++)
        {
            var ep = evalPeriods[rand.Next(evalPeriods.Count)];
            var tIdx = rand.Next(kpiTitles.Length);
            var startDate = ep.PostedAt.AddDays(rand.Next(5, 15));
            kpis.Add(new tblKPI
            {
                EvaluationPeriodId = ep.Id,
                Title = $"{kpiTitles[tIdx]} {i + 1}",
                Description = $"Measure and achieve the {kpiTitles[tIdx].ToLower()} for this evaluation period.",
                DescriptionAr = $"قياس وتحقيق {kpiTitlesAr[tIdx]} لفترة التقييم هذه.",
                Deadline = startDate.AddDays(rand.Next(30, 90)),
                StartDate = startDate,
                EndDate = startDate.AddDays(rand.Next(60, 120)),
                Weight = rand.Next(5, 30),
                StatusId = i < 80 ? statusActive : (i < 120 ? statusCompleted : statusPending),
                CompetencyId = competencies[rand.Next(competencies.Count)].Id,
                CompetencyLevelId = compLevels[rand.Next(compLevels.Count)].Id,
                PriorityId = priorities[rand.Next(priorities.Count)].Id,
                CreatedBy = sysUsers[rand.Next(sysUsers.Count)].Id,
                CreationDate = startDate,
            });
        }
        context.tblKPIs.AddRange(kpis);
        context.SaveChanges();

        // 16. Employee KPIs (120)
        var empKPIs = new List<tblEmployeeKPI>();
        for (int i = 0; i < 120; i++)
        {
            var emp = employees[rand.Next(employees.Count)];
            var kpi = kpis[rand.Next(kpis.Count)];
            var startWork = kpi.StartDate?.AddDays(rand.Next(1, 10));
            empKPIs.Add(new tblEmployeeKPI
            {
                EmployeeId = emp.Id,
                KPIId = kpi.Id,
                StartWorking = startWork,
                EndWorking = i < 70 ? startWork?.AddDays(rand.Next(20, 60)) : null,
                FinalScore = i < 70 ? Math.Round(rand.NextDouble() * 40 + 60, 1) : null,
                Feedback = i < 70 ? "Good performance overall. Areas for improvement identified." : null,
                StatusId = i < 70 ? statusCompleted : (i < 100 ? statusActive : statusPending),
                AppliedAt = startWork ?? DateTime.Now.AddDays(-rand.Next(30, 180)),
                CreationDate = startWork ?? DateTime.Now.AddDays(-rand.Next(30, 180)),
            });
        }
        context.tblEmployeeKPIs.AddRange(empKPIs);
        context.SaveChanges();

        // 17. Evidence (80)
        var evidenceFiles = new[] { "report.pdf", "presentation.pptx", "data.xlsx", "summary.docx", "analysis.pdf" };
        var evidences = new List<tblEvidence>();
        for (int i = 0; i < 80; i++)
        {
            var ekpi = empKPIs[rand.Next(empKPIs.Count)];
            var fileName = evidenceFiles[rand.Next(evidenceFiles.Length)];
            evidences.Add(new tblEvidence
            {
                EmployeeKPIId = ekpi.Id,
                OriginalFileName = $"evidence_{i + 1}_{fileName}",
                StoredFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}",
                ContentType = fileName.EndsWith(".pdf") ? "application/pdf" : "application/octet-stream",
                FileExtension = Path.GetExtension(fileName),
                FileSizeBytes = rand.Next(50000, 5000000),
                StoragePath = $"Evidence/{ekpi.guid}/{fileName}",
                StatusId = i < 50 ? statusCompleted : (i < 65 ? statusUnderReview : statusPending),
                ReviewNote = i < 50 ? "Reviewed and approved" : null,
                ReviewedAt = i < 50 ? DateTime.Now.AddDays(-rand.Next(1, 30)) : null,
                CreationDate = DateTime.Now.AddDays(-rand.Next(10, 120)),
            });
        }
        context.tblEvidences.AddRange(evidences);
        context.SaveChanges();

        // 18. Performance Scores (100)
        var perfScores = new List<tblPerformanceScore>();
        for (int i = 0; i < 100; i++)
        {
            var emp = employees[i % employees.Count];
            var ep = evalPeriods[i % evalPeriods.Count];
            var prod = Math.Round(rand.NextDouble() * 30 + 65, 1);
            var qual = Math.Round(rand.NextDouble() * 30 + 65, 1);
            var collab = Math.Round(rand.NextDouble() * 30 + 65, 1);
            var innov = Math.Round(rand.NextDouble() * 30 + 60, 1);
            var overall = Math.Round((prod + qual + collab + innov) / 4, 1);
            perfScores.Add(new tblPerformanceScore
            {
                EmployeeId = emp.Id,
                EvaluationPeriodId = ep.Id,
                OverallScore = overall,
                ProductivityScore = prod,
                QualityScore = qual,
                CollaborationScore = collab,
                InnovationScore = innov,
                PerformanceLabel = overall >= 85 ? "Excellent" : overall >= 70 ? "Good" : overall >= 55 ? "Average" : "Needs Improvement",
                CalculatedAt = DateTime.Now.AddDays(-rand.Next(1, 60)),
                CreationDate = DateTime.Now.AddDays(-rand.Next(1, 60)),
            });
        }
        context.tblPerformanceScores.AddRange(perfScores);
        context.SaveChanges();

        // 19. Notifications (150)
        var notifMessages = new (string En, string Ar)[]
        {
            ("New evaluation period has been started.", "تم بدء فترة تقييم جديدة."),
            ("Your KPI has been approved.", "تمت الموافقة على مؤشر الأداء الخاص بك."),
            ("Please submit your evidence for review.", "يرجى تقديم الأدلة للمراجعة."),
            ("Performance score has been calculated.", "تم حساب درجة الأداء."),
            ("New task has been assigned to you.", "تم تعيين مهمة جديدة لك."),
            ("Your submission has been reviewed.", "تمت مراجعة طلبك."),
            ("Evaluation deadline is approaching.", "الموعد النهائي للتقييم يقترب."),
            ("Your performance report is ready.", "تقرير الأداء الخاص بك جاهز."),
            ("New feedback has been provided.", "تم تقديم ملاحظات جديدة."),
            ("System maintenance scheduled.", "صيانة النظام مجدولة."),
        };

        var notifications = new List<tblNotification>();
        for (int i = 0; i < 150; i++)
        {
            var msg = notifMessages[rand.Next(notifMessages.Length)];
            var emp = employees[rand.Next(employees.Count)];
            notifications.Add(new tblNotification
            {
                EmployeeId = emp.Id,
                Message = msg.En,
                MessageAr = msg.Ar,
                IsRead = rand.Next(3) > 0,
                CreationDate = DateTime.Now.AddDays(-rand.Next(0, 90)),
            });
        }
        context.tblNotifications.AddRange(notifications);
        context.SaveChanges();

        // 20. Audit Logs (300)
        var logActions = new[] { "Insert", "Update", "Delete" };
        var logTables = new[] { "Employee", "Organization", "KPI", "EvaluationPeriod", "Evidence", "PerformanceScore", "Department", "Competency" };
        var auditLogs = new List<tblAuditLog>();
        for (int i = 0; i < 300; i++)
        {
            var action = logActions[rand.Next(logActions.Length)];
            var table = logTables[rand.Next(logTables.Length)];
            var userId = sysUsers[rand.Next(sysUsers.Count)].Id;
            auditLogs.Add(new tblAuditLog
            {
                Action = action,
                TableName = table,
                AffectedRecord = (rand.Next(1, 200)).ToString(),
                UserId = userId,
                OldValues = action == "Update" ? $"{{\"Status\":\"Active\",\"Score\":{rand.Next(60, 95)}}}" : null,
                NewValues = action != "Delete" ? $"{{\"Status\":\"{(rand.Next(2) > 0 ? "Completed" : "Active")}\",\"Score\":{rand.Next(60, 100)}}}" : null,
                Timestamp = DateTime.Now.AddDays(-rand.Next(0, 180)),
                CreationDate = DateTime.Now.AddDays(-rand.Next(0, 180)),
            });
        }
        context.tblAuditLogs.AddRange(auditLogs);
        context.SaveChanges();

        // 21. Temporary Data (15 pending requests)
        var tempData = new List<tblTemporaryData>();
        for (int i = 0; i < 15; i++)
        {
            var org = orgs[rand.Next(orgs.Count)];
            tempData.Add(new tblTemporaryData
            {
                OrganizationGuid = org.guid,
                UserId = sysUsers.Where(s => s.UserRoleId == roles[2].Id).ToList()[rand.Next(10)]?.Id,
                NewOrgName = $"{org.OrgName} Updated",
                NewOrgNameAr = $"{org.OrgNameAr} محدث",
                NewBusinessNumber = $"CR{rand.Next(100000, 999999)}",
                NewAddress = $"Jeddah, District {rand.Next(1, 15)}",
                NewWebsite = org.Website,
                NewIndustry = org.Industry,
                StatusId = statusPending,
                CreationDate = DateTime.Now.AddDays(-rand.Next(1, 30)),
            });
        }
        context.tblTemporaryDatas.AddRange(tempData);
        context.SaveChanges();
    }
}

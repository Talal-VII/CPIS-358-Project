using Microsoft.AspNetCore.Identity;

namespace MajorMate.Models;

// the starting data, it is added only one time when the tables are empty
public static class SeedData
{
    public static void Add(MajorMateDbContext db)
    {
        AddAdmin(db);

        // if there are universities then the data was added before
        if (db.Universities.Any())
        {
            return;
        }

        string salary = "About 6,300 SAR a month for a first job. This is for all computing and IT majors together " +
            "(2021 graduates, National Labor Observatory)";
        string rate = "We did not find an official number for this major yet";
        string years = "5 years (1 year of preparation). Some universities have it 4 years";

        Major cs = AddMajor(db, "Computer Science");
        cs.Code = "CS";
        cs.Description = "Computer Science is all about how computers and software really work. It has a lot of math and logic.";
        cs.Overview = "Computer Science is the study of how computers and software actually work. It's not just \"learning to code\". " +
            "You learn how to think step by step, solve problems, and build programs that are fast and smart. " +
            "A lot of the apps, games and AI tools we use every day were built by people with a CS background. " +
            "It is one of the hardest majors in the college because it has a lot of math and logic. " +
            "But if you like solving puzzles and you don't give up easily, it can be really fun.";
        cs.Years = years;
        cs.Subjects = "Programming\nData Structures\nAnalysis and Design of Algorithms\nOperating Systems\nArtificial Intelligence\nSoftware Engineering\nDatabases";
        cs.SkillsNeeded = "Good at math\nPatience, as your code will break a lot\nLogical thinking\nReady to study alone and practice outside class";
        cs.SkillsGained = "Programming in more than one language\nSolving big problems by breaking them down into smaller ones\nUnderstanding how computers work\nBuilding a real software and working in a team";
        cs.Careers = "Software Developer\nAI / Machine Learning Engineer\nGame Developer\nResearcher or university professor";
        cs.GoodFit = "You'll enjoy CS if you like math, solving hard problems, and spending hours building something until it works.";
        cs.BadFit = "If you hate math or don't like sitting in front of a screen for long, CS will feel very hard.";
        cs.EmploymentRate = rate;
        cs.AverageSalary = salary;

        Major it = AddMajor(db, "Information Technology");
        it.Code = "IT";
        it.Description = "IT is about the technology that companies use every day, like networks, servers and security. " +
            "Instead of building new software, you make sure everything runs well and stays safe. It is more hands-on and has less theory than CS.";
        it.Overview = "Information Technology is about the tech that companies and people use every day: networks, servers, the cloud, and security. " +
            "CS students build new software. IT students make sure all the systems are set up right, running well, and safe from hackers. " +
            "IT is more hands-on than CS. You still learn some programming, but most of the time you're working with real systems and solving real problems.";
        it.Years = years;
        it.Subjects = "Computer Networks\nNetwork Security\nCloud Computing\nSystem Administration\nDatabases\nWeb Technologies";
        it.SkillsNeeded = "Interest in how devices and the internet work\nProblem solving\nPatience with fixing things step by step";
        it.SkillsGained = "Setting up and managing networks and servers\nProtecting systems from attacks\nWorking with cloud services\nFixing technical problems quickly";
        it.Careers = "Network Engineer\nCybersecurity Specialist\nCloud Engineer\nSystem Administrator\nIT Support Specialist";
        it.GoodFit = "You'll enjoy IT if you like setting things up, fixing problems, and working with real devices more than writing long code.";
        it.BadFit = "If you don't like troubleshooting or you want to build apps from zero, CS might fit you better.";
        it.EmploymentRate = rate;
        it.AverageSalary = salary;

        Major infoSys = AddMajor(db, "Information Systems");
        infoSys.Code = "IS";
        infoSys.Description = "Information Systems mixes technology with business. You learn how companies use systems and data to work better and make decisions. " +
            "You still code, but you also learn how to understand what a business needs.";
        infoSys.Overview = "Information Systems mixes technology with business. You learn how companies use systems and data to do their work better and make smarter decisions. " +
            "An IS student is like the bridge between the tech team and the business team, because you understand both sides. " +
            "You still learn programming and databases, but you also learn how to study a company's problem, plan a system for it, and manage the project.";
        infoSys.Years = years;
        infoSys.Subjects = "Principles of Information Systems\nDatabase Management Systems\nSystems Analysis and Design\nInformation and Computer Security\nInternet Applications and Web Development\nHuman-Computer Interaction";
        infoSys.SkillsNeeded = "Interest in both technology and business\nGood communication\nOrganized thinking";
        infoSys.SkillsGained = "Analyzing what a business needs and designing a system for it\nWorking with databases and data\nBuilding websites and simple applications\nManaging projects and working with different teams";
        infoSys.Careers = "Systems Analyst\nBusiness Analyst\nData / BI Analyst\nIT Consultant\nProject Manager";
        infoSys.GoodFit = "You'll enjoy IS if you like technology but also like talking to people, planning, and understanding how businesses work.";
        infoSys.BadFit = "If you only want deep programming and nothing about business, CS is probably a better choice.";
        infoSys.EmploymentRate = rate;
        infoSys.AverageSalary = salary;

        University kau = new University();
        kau.Name = "King Abdulaziz University";
        kau.City = "Jeddah";
        kau.Type = "Public";
        kau.Language = "English";
        kau.Admission = "Weighted percentage: 30% high school, 30% Qudurat, 30% Tahsili, 10% STEP. The high school certificate can't be older than 5 years";
        kau.Fees = "Free for Saudi students";
        kau.Support = "Monthly allowance of 990 SAR";
        kau.JobResults = "We did not find an official number yet";
        kau.Website = "https://www.kau.edu.sa";
        db.Universities.Add(kau);

        University ksu = new University();
        ksu.Name = "King Saud University";
        ksu.City = "Riyadh";
        ksu.Type = "Public";
        ksu.Language = "English";
        ksu.Admission = "Weighted percentage: 30% high school, 30% Qudurat, 40% Tahsili. The high school certificate can't be older than 5 years";
        ksu.Fees = "Free for Saudi students";
        ksu.Support = "Monthly allowance of 990 SAR";
        ksu.JobResults = "51% of graduates from all majors got a job within one year (2021 graduates, National Labor Observatory)";
        ksu.Website = "https://ksu.edu.sa";
        db.Universities.Add(ksu);

        // Saudi Electronic University got a new name in September 2026
        University seu = new University();
        seu.Name = "Prince Musaid bin Abdulrahman University (was Saudi Electronic University)";
        seu.City = "Riyadh, with branches in other cities";
        seu.Type = "Public";
        seu.Language = "English";
        seu.Admission = "Weighted percentage: 40% high school, 30% Qudurat, 30% English test (STEP or IELTS). No limit on how old the high school certificate is";
        seu.Fees = "265 SAR for each credit hour (VAT is added for non-Saudi students)";
        seu.Support = "Scholarships from outside donors only";
        seu.JobResults = "We did not find an official number yet";
        seu.Website = "https://seu.edu.sa";
        db.Universities.Add(seu);

        // save first, so every major and university gets an id
        db.SaveChanges();

        AddLink(db, cs, kau);
        AddLink(db, it, kau);
        AddLink(db, infoSys, kau);
        AddLink(db, cs, ksu);
        AddLink(db, it, ksu);
        AddLink(db, infoSys, ksu);
        AddLink(db, cs, seu);
        AddLink(db, it, seu);
        db.SaveChanges();
    }

    // use the major if it is already in the database, or make a new one
    private static Major AddMajor(MajorMateDbContext db, string name)
    {
        var major = db.Majors.FirstOrDefault(m => m.Name == name);
        if (major == null)
        {
            major = new Major();
            major.Name = name;
            db.Majors.Add(major);
        }
        return major;
    }

    private static void AddLink(MajorMateDbContext db, Major major, University university)
    {
        MajorUniversity link = new MajorUniversity();
        link.MajorId = major.Id;
        link.UniversityId = university.Id;
        db.MajorUniversities.Add(link);
    }

    // the admin account for the demo
    private static void AddAdmin(MajorMateDbContext db)
    {
        if (db.Users.Any(u => u.IsAdmin))
        {
            return;
        }

        User admin = new User();
        admin.Name = "Admin";
        admin.Email = "admin@majormate.com";
        admin.IsAdmin = true;
        var hasher = new PasswordHasher<User>();
        admin.PasswordHash = hasher.HashPassword(admin, "Admin1234");
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

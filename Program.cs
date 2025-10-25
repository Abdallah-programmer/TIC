 
using System;
using System.Linq;
using static onlineF24learning.courserepo;

namespace onlineF24learning
{
    // simple console UI, primitive style
    internal class Program
    {
        static DrionlineF24learning mgr = new DrionlineF24learning();
        const string dataPath = "courses.txt";

        static void Main(string[] args)
        {
            // demo sample courses
            var math = new mathcourse(1, "Algebra", 20);
            var history = new historycourse(2, "World History", 15);
            var programming = new programmingcourse(3, "C# Basics", 25);

            // subscribe small event
            math.CourseCompleted += OnCourseCompleted;
            history.CourseCompleted += OnCourseCompleted;
            programming.CourseCompleted += OnCourseCompleted;

            mgr.addcourse(math);
            mgr.addcourse(history);
            mgr.addcourse(programming);

            Console.WriteLine("Welcome to the very simple course DrionlineF24learning (beginners edition)\n");

            RunUI();
        }

        static void RunUI()
        {
            while (true)
            {
                ShowMenu();
                Console.Write("Enter command (number or name): ");
                var cmd = (Console.ReadLine() ?? "").Trim().ToLower();
                if (string.IsNullOrEmpty(cmd)) continue;

                if (cmd == "0" || cmd == "exit" || cmd == "quit")
                {
                    Console.WriteLine("Goodbye.");
                    return;
                }

                switch (cmd)
                {
                    case "1":
                    case "add":
                        HandleAdd();
                        break;
                    case "2":
                    case "list":
                        HandleList();
                        break;
                    case "3":
                    case "complete":
                        HandleComplete();
                        break;
                    case "4":
                    case "save":
                        HandleSave();
                        break;
                    case "5":
                    case "load":
                        HandleLoad();
                        break;
                    case "6":
                    case "find":
                        HandleFind();
                        break;
                    case "7":
                    case "remove":
                        HandleRemove();
                        break;
                    case "8":
                    case "enroll":
                        HandleEnroll();
                        break;
                    case "help":
                    case "h":
                        // show menu again
                        break;
                    default:
                        Console.WriteLine("Unknown command. Type 'help' to see available commands.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("Options:");
            Console.WriteLine("1) Add Course     (or type 'add')");
            Console.WriteLine("2) List Courses   (or type 'list')");
            Console.WriteLine("3) Complete Course(or type 'complete')");
            Console.WriteLine("4) Save to file   (or type 'save')");
            Console.WriteLine("5) Load from file (or type 'load')");
            Console.WriteLine("6) Find by name   (or type 'find')");
            Console.WriteLine("7) Remove Course  (or type 'remove')");
            Console.WriteLine("8) Enroll/Unenroll(e.g. 'enroll')");
            Console.WriteLine("0) Exit           (or type 'exit')");
        }

        static void HandleAdd()
        {
            Console.Write("Type (math/history/programming): ");
            var type = (Console.ReadLine() ?? "").Trim().ToLower();
            Console.Write("Name: ");
            var name = (Console.ReadLine() ?? "").Trim();
            if (!validator.isvalidname(name))
            {
                Console.WriteLine("Invalid name (min 3 chars). Aborting.");
                return;
            }
            Console.Write("Enrolled students (number): ");
            if (!int.TryParse(Console.ReadLine(), out int count) || !validator.isvalidstudentcount(count))
            {
                Console.WriteLine("Invalid student count. Aborting.");
                return;
            }

            var id = mgr.getnextid();
             baseclass newCourse = null;
            switch (type)
            {
                case "math":
                    newCourse = new mathcourse(id, name, count);
                    break;
                case "history":
                    newCourse = new historycourse(id, name, count);
                    break;
                case "programming":
                case "prog":
                    newCourse = new programmingcourse(id, name, count);
                    break;
                default:
                    Console.WriteLine("Unknown type. Use math/history/programming.");
                    return;
            }

            newCourse.CourseCompleted += OnCourseCompleted;
            mgr.addcourse(newCourse);
            Console.WriteLine("Course added.");
        }

        static void HandleList()
        {
            Console.WriteLine("Courses:");
            if (mgr.courses.Count == 0)
            {
                Console.WriteLine("(no courses)");
                return;
            }
            mgr.showall();
        }

        static void HandleComplete()
        {
            Console.Write("Course ID to complete: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid id.");
                return;
            }
            var c = mgr.findbyid(id);
            if (c == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }
            c.completecourse();
        }

        static void HandleSave()
        {
            try
            {
                courserepo.savefile(dataPath, mgr.courses);
                Console.WriteLine($"Saved to {dataPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Save failed: " + ex.Message);
            }
        }

        static void HandleLoad()
        {
            try
            {
                var loaded = courserepo.loadfile(dataPath);
                mgr.courses.Clear();
                foreach (var lc in loaded)
                {
                    lc.CourseCompleted += OnCourseCompleted;
                    mgr.addcourse(lc);
                }
                Console.WriteLine($"Loaded {loaded.Count} courses from {dataPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Load failed: " + ex.Message);
            }
        }

        static void HandleFind()
        {
            Console.Write("Search name (partial): ");
            var part = (Console.ReadLine() ?? "").Trim();
            var found = mgr.findbyname(part).ToList();
            Console.WriteLine($"Found {found.Count} items:");
            foreach (var f in found)
            {
                f.displayinfo();
            }
        }

        static void HandleRemove()
        {
            Console.Write("ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid id.");
                return;
            }
            Console.Write("Are you sure? (y/n): ");
            var conf = (Console.ReadLine() ?? "").Trim().ToLower();
            if (conf != "y") { Console.WriteLine("Aborted."); return; }
            if (mgr.removecourse(id)) Console.WriteLine("Removed."); else Console.WriteLine("Not found.");
        }

        static void HandleEnroll()
        {
            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid id.");
                return;
            }
            var c = mgr.findbyid(id);
            if (c == null) { Console.WriteLine("Not found."); return; }
            Console.Write("Action (e=Enroll, u=Unenroll): ");
            var action = (Console.ReadLine() ?? "").Trim().ToLower();
            if (action == "e")
            {
                c.enrollstudent();
                Console.WriteLine($"Enrolled -> {c.EnrolledStudents}");
            }
            else if (action == "u")
            {
                if (c.unenrollstudent()) Console.WriteLine($"Unenrolled -> {c.EnrolledStudents}"); else Console.WriteLine("Cannot unenroll; count already 0.");
            }
            else Console.WriteLine("Unknown action.");
        }

        // Delegate/event handler
        static void OnCourseCompleted(object sender, EventArgs e)
        {
            var course = sender as  baseclass;
            Console.WriteLine($"Course completed: {course?.Name}");
        }
    }
}

using onlineF24learning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace onlineF24learning
{
    // simple history course class
    public class historycourse : baseclass
    {
        // static count for demo
        public static int TotalHistoryCourses = 0;

        public historycourse(int id, string name, int students) : base(id, name, students)
        {
            TotalHistoryCourses = TotalHistoryCourses + 1;
        }

        // show info
        public override void displayinfo()
        {
            Console.WriteLine("[History] ID: " + id + ", Name: " + name + ", Enrolled: " + students);
        }
    }

    // small DrionlineF24learning, keep simple
    public class DrionlineF24learning
    {
        // list hold courses
        public List<baseclass> courses = new List<baseclass>();

        // add course to list
        public void addcourse(baseclass c)
        {
            courses.Add(c);
        }

        // show all courses (simple loop)
        public void showall()
        {
            for (int i = 0; i < courses.Count; i++)
            {
                courses[i].displayinfo();
            }
        }

        // find by id, naive loop
        public baseclass findbyid(int id)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].id == id) return courses[i];
            }
            return null;
        }

        // find by name (partial), simple and case-insensitive
        public IEnumerable<baseclass> findbyname(string part)
        {
            if (string.IsNullOrEmpty(part)) return Enumerable.Empty<baseclass>();
            part = part.ToLower();
            return courses.Where(c => (c.name ?? "").ToLower().Contains(part));
        }

        // next id naive (count + 1)
        public int getnextid()
        {
            return courses.Count + 1;
        }

        // remove course if found
        public bool removecourse(int id)
        {
            var c = findbyid(id);
            if (c == null) return false;
            courses.Remove(c);
            return true;
        }
    }
    // simple math course class, student style
    public class mathcourse : baseclass
    {
        // static count for demo
        public static int TotalMathCourses = 0;

        public mathcourse(int id, string name, int students) : base(id, name, students)
        {
            TotalMathCourses = TotalMathCourses + 1;
        }

        // show info, small
        public override void displayinfo()
        {
            Console.WriteLine("[Math] ID: " + id + ", Name: " + name + ", Enrolled: " + students);
        }
    }
    // simple programming course class
    public class programmingcourse : baseclass
    {
        // static count for demo
        public static int TotalProgrammingCourses = 0;

        public programmingcourse(int id, string name, int students) : base(id, name, students)
        {
            TotalProgrammingCourses = TotalProgrammingCourses + 1;
        }

        // show info
        public override void displayinfo()
        {
            Console.WriteLine("[Prog] ID: " + id + ", Name: " + name + ", Enrolled: " + students);
        }
    }




}

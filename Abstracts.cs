using onlineF24learning;
using System;

namespace onlineF24learning
{
    // very small baseclass. simple and not perfect.
    // student style comments, easy to read
    public class baseclass : IBaseInterfaces
    {
        // public fields (very simple, student style)
        public int id;
        public string name;
        public int students;

        // event: do when course complete
        public delegate void SimpleEvent(object s, EventArgs e);
        public SimpleEvent CourseCompleted;

        public baseclass(int id, string name, int students = 0)
        {
            this.id = id;
            this.name = name;
            this.students = students;
        }

        // simple interface impl
        public int Id { get { return id; } }
        public string Name { get { return name; } set { name = value; } }

        // helper for UI
        public int EnrolledStudents { get { return students; } }

        // methods: primitive names
        public void completecourse()
        {
            // raise event if any
            if (CourseCompleted != null)
                CourseCompleted(this, EventArgs.Empty);
        }

        public bool enrollstudent()
        {
            // add one student
            students = students + 1;
            return true;
        }

        public bool unenrollstudent()
        {
            // remove one student if possible
            if (students <= 0) return false;
            students = students - 1;
            return true;
        }

        // show info to console
        public virtual void displayinfo()
        {
            Console.WriteLine("[Base] ID: " + id + ", Name: " + name + ", Students: " + students);
        }
    }
}
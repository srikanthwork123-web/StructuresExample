using System;

namespace StructuresExample
{
    //create structure called "Student"
    struct Student
    {
        //data members in structure
        public int studentid;
        public string studentname;
        public int marks;
    }

    class Program
    {
        static void Main()
        {
            //create structure refrencevariable (instance)
            Student s;
            //student s=new student();

            //set data into data members of structure variable
            s.studentid = 1;
            s.studentname = "Scott";
            s.marks = 70;

            //get data from data members of structure variable
            Console.WriteLine(s.studentid);
            Console.WriteLine(s.studentname);
            Console.WriteLine(s.marks);

            Console.ReadKey();
        }
    }
}



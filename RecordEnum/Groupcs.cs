using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordEnum
{
    internal class Groupcs
    {
        static int GroupCount = 0;
        public int GroupId { get; init; }
        public string GroupName;
        public enum grouptype { Online, Offline, Mixed };
        public grouptype Grouptype;
        public Student[] Students;
        public Groupcs(string groupName, grouptype grouptype, Student[] students)
        {
            GroupName = groupName;
            Grouptype = grouptype;
            Students = students;
            GroupCount++;
            GroupId = GroupCount;
        }
        public void GetGroupInfo()
        {
            Console.WriteLine($"{GroupId},{GroupName},{Grouptype}");
            foreach (var student in Students)
            {
                Student.GetInfo(student);
            }
        }
        public void GetStudent(int id)
        {
            foreach (Student student in Students)
            {
                if (student.Id == id)
                {
                    Student.GetInfo(student);
                    return;
                }
                
                
            }
            Console.WriteLine("There is no student with this id");

        }

        public void AddStudent(Student student)
        {
            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = student;
        }

        public void Search(string search)
        {
            foreach (Student student in Students)
            {
                if (student.Name.ToLower().Contains(search.ToLower()) || student.Surname.ToLower().Contains(search.ToLower()))
                {
                    Student.GetInfo(student);
                    return;
                }
                
            }
            Console.WriteLine("No student found with this name or surname");
        }

        public void RemoveStudent(int id)
        {
            for (int i = 0; i < Students.Length; i++)
            {
                if (Students[i].Id == id)
                {
                    for (int j = i; j < Students.Length - 1; j++)
                    {
                        Students[j] = Students[j + 1];
                    }
                    Array.Resize(ref Students, Students.Length - 1);
                    Console.WriteLine("Student removed successfully");
                    return;
                }
            }
            Console.WriteLine("There is no student with this id");
        }
        public void ShowAllStudents()
        {
            foreach (Student student in Students)
            {
                Student.GetInfo(student);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecordEnum
{
    internal class Student
    {


        public static int Count = 0;
        public string Name;
        public int Id { get; init; }
        public string Surname;
        public gender Gender;
        public enum gender { Male, Female }
        public Student(string name, string surname, gender gender)
        {
            Name = name;
            Surname = surname;
            Gender = gender;
            Count++;
            Id = Count;
        }

        public static void GetInfo(Student student)
        {
            Console.WriteLine($"{student.Name},{student.Id},{student.Surname},{student.Gender}");
            
        }
    }
}

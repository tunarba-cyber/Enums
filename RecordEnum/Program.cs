using static RecordEnum.Student;

namespace RecordEnum
{
    internal class Program
    {
        static void Main()
        {
            Student student = new Student("Tunar", "Yılmaz", Student.gender.Male);
            Student student2= new Student("Sena", "Yılmaz", Student.gender.Female);
            Student student3=new Student("Mert","Müldür", Student.gender.Male);
            //9 telebe coxdue
            Student student4 =  new Student("Ayşe", "Yılmaz", Student.gender.Female);
            Student student5 = new Student("Mehmet", "Kaya", Student.gender.Male);
            Student student6 = new Student("Fatma", "Özdemir", Student.gender.Female);
            Student student7 = new Student("Ali", "Şahin", Student.gender.Male);
            Student student8 = new Student("Zeynep", "Çetin", Student.gender.Female);
            Student student9 = new Student("Emre", "Demir", Student.gender.Male);
            Groupcs group = new Groupcs("P123", Groupcs.grouptype.Offline, new Student[] { student, student2, student3 });
            Groupcs group2 = new Groupcs("G678", Groupcs.grouptype.Online, new Student[] { student4, student5, student6 });
            Groupcs group3 = new Groupcs("M938", Groupcs.grouptype.Mixed, new Student[] { student7, student8, student9 });
            group.GetGroupInfo();
            group.GetStudent(4);
            group.Search("tun");
            group.RemoveStudent(2);

        }
    }
}

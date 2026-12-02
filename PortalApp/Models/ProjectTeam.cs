namespace PortalApp.Models;

public class ProjectTeam
{
    private List<Student> students =new List<Student>();

    public ProjectTeam()
    {
        Student s=new Student();
        s.Id=1;
        s.FirstName="Omkar";
        s.LastName="Kurnae";

        students.Add(s);
        students.Add(new Student{Id=2,FirstName="Roshan",LastName="Patil"});
    }

    public List<Student>GetAllStudents()
    {
        return students;
    }
}
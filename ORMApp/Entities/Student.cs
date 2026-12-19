using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TrasfolwerStudentsApp.Entities;


[Table("Student")]

public class Student
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public int Id{get;set;}
    [Column("studname",TypeName ="varchar(50)")]

    public string?StudName{get;set;}

    [Column("Age")]
    public int Age{get;set;}

    [Column("City",TypeName ="varchar(50)")]
    public string? City{get;set;}
}
using Domain.Models;
using Project2.Helpers.Extensions;
using Repositories.Exceptions;
using Services.Services;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    public class StudentController
    {
        private readonly IStudentService studentService;

        public StudentController()
        {
            studentService = new StudentService();
        }
        public async Task Create()
        {
            List<Student> students = await studentService.GetAllAsync();
            ConsoleColor.Blue.WriteConsole("Add fullname");
        FullName: string fullName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(fullName) && !fullName.Any(char.IsDigit))
            {
                if (!students.Any(m => m.FullName.Equals(fullName, StringComparison.OrdinalIgnoreCase)))

                    ConsoleColor.Blue.WriteConsole("Add email");
                EmailStudent: string emailStudent = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(emailStudent) && emailStudent.Any(e => e == '@'))
                {
                    if (!students.Any(m => m.Email.Equals(emailStudent, StringComparison.OrdinalIgnoreCase)))
                    {
                        ConsoleColor.Blue.WriteConsole("Add age");
                    studentAge: string studentAge = Console.ReadLine();
                        bool isCorrectFormat = int.TryParse(studentAge, out int stuAge);
                        if (isCorrectFormat )
                        {
                            if (stuAge > 15 && stuAge < 50)
                            {


                                ConsoleColor.Blue.WriteConsole("Add adress");
                            Adress: string adressStudent = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(adressStudent))
                                {
                                    ConsoleColor.White.WriteConsole("Add group id");
                                    string groupId = Console.ReadLine();
                                    bool IsCorrectFormat = int.TryParse(groupId, out int stuGroupId);
                                    if (isCorrectFormat)
                                    {
                                        Student student = new Student();
                                        student.FullName = fullName;
                                        student.Email = emailStudent;
                                        student.Age = stuAge;
                                        student.Adress = adressStudent;
                                        student.StudentGroups = new List<StudentGroup>()
                                {
                                    new StudentGroup()
                                    {
                                        GroupId = stuGroupId,
                                        StudentId = student.Id,
                                    }
                                };
                                        await studentService.CreateAsync(student);
                                        ConsoleColor.Green.WriteConsole("Data successfuly created");
                                    }
                                }
                                else
                                {
                                    ConsoleColor.Red.WriteConsole("Add adress again");
                                    goto Adress;
                                }
                            }
                            else
                            {
                                ConsoleColor.Red.WriteConsole("The student must be more than 15 and less than 50 years old.");
                                goto studentAge;

                            }
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("Add age again");
                            goto studentAge;
                        }

                    }
                    else
                    {

                        ConsoleColor.Red.WriteConsole("Add email");
                        goto EmailStudent;
                    }

                }
                else
                {
                    ConsoleColor.Red.WriteConsole("Add email");
                    goto EmailStudent;
                }

            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add name");
                goto FullName;
            }

        }

        public async Task Delete()
        {

            Console.WriteLine("Add Id");
        studentId: string studentId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(studentId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    
                        await studentService.DelateAsync(id);
                        ConsoleColor.Green.WriteConsole("Data successfuly deleted");

                }
                catch (Exception ex)
                {

                    ConsoleColor.Red.WriteConsole("Not found");
                    goto studentId;
                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add id");
                goto studentId;
            }

        }

        public async Task GetAll()
        {
            {
                List<Student> students = await studentService.GetAllAsync();
                if (students.Count == 0)
                {
                    ConsoleColor.Red.WriteConsole("Date not found, please add date.");
                    await Create();


                }

                foreach (var item in students)
                {
                    Console.WriteLine($" Id- {item.Id},FullName- {item.FullName}, Email-{item.Email}, Adress-{item.Adress}, Age-{item.Age}");
                }
            }

        }

        public async Task GetAllWithGroupsAndEducations()
        {
           var  students = await studentService.GetAllWithGroupsAndEducations();
            foreach (var student in students)
            {
                Console.WriteLine($" Id- {student.Id},FullName- {student.FullName}, " +
                    $"Email-{student.Email}, Adress-{student.Adress}, " +
                    $"Age-{student.Age}");

                foreach (var studentGroup in student.StudentGroups)
                {
                    var group = studentGroup.Group;
                    string educationName = "";
                    if (group.Education != null)
                    {
                        educationName = group.Education.Name;
                    }
                    Console.WriteLine($"GroupId-{group.Id}," +
                        $"GroupName -{group.Name}," +
                        $"Education Name -{educationName}");

                }

            }

        }

        public async Task GetById()
        {
            Console.WriteLine("Add Id");
        studentId: string studentId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(studentId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    Student student = await studentService.GetByIdAsync(id);

                    ConsoleColor.White.WriteConsole($" Id- {student.Id},FullName- {student.FullName}, Email-{student.Email}, Adress-{student.Adress},Age-{student.Age}");

                }
                catch (Exception ex)
                {
                    ConsoleColor.Red.WriteConsole("Not found");
                    goto studentId;


                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add Id");
                goto studentId;
            }

        }

        public async Task Search()
        {
            Console.WriteLine("Add text");
        Text: string searchText1 = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(searchText1))
            {
                try
                {
                    List<Student> students = await studentService.GetAllWhitConditionAsync(m => m.FullName.Trim().Contains(searchText1.Trim()));
                    foreach (var student in students)
                    {
                        ConsoleColor.White.WriteConsole($" Id- {student.Id},FullName- {student.FullName}, Email-{student.Email}, Adress-{student.Adress},Age-{student.Age}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    goto Text;
                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add text");
                goto Text;
            }
        }

        public async Task Update()
        {
            Console.WriteLine("Add Id");
        StudentId: string studentId = Console.ReadLine();
            bool correctFormat = int.TryParse(studentId, out int id);
            if (correctFormat)
            {
                try
                {
                    Student student = await studentService.GetByIdAsync(id);
                    List<Student> students = await studentService.GetAllAsync();
                    Console.WriteLine("Add new Name");
                NameStudent: string stuFullName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(stuFullName))
                    {

                        if (!students.Any(m => m.FullName.Equals(stuFullName, StringComparison.OrdinalIgnoreCase)))
                        {

                            student.FullName = stuFullName;
                        }
                    }
                    Console.WriteLine("Add new adress");

                    string studentAdress = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(studentAdress))
                    {

                        student.Adress = studentAdress;
                    }
                    Console.WriteLine("Add new Email");
                EmailStudent: string studentEmail = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(studentEmail) && studentEmail.Any(e => e == '@'))
                    {
                        if (!students.Any(m => m.Email.Equals(studentEmail, StringComparison.OrdinalIgnoreCase)))
                        {
                            student.Email = studentEmail;
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("This name education already exists, please select another name.");
                            goto EmailStudent;
                        }

                    }
                    Console.WriteLine("Add new age");
                studentAge: string studentAge = Console.ReadLine();
                    bool isCorrectFormat = int.TryParse(studentAge, out int stuAge);
                    if (isCorrectFormat)
                    {
                        if (stuAge > 15 && stuAge < 50)
                        {
                            student.Age = stuAge;
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("The student must be more than 15 and less than 50 years old.");
                            goto studentAge;
                        }

                    }
                    ConsoleColor.White.WriteConsole("Add group id");
                    string groupId = Console.ReadLine();
                    bool IsCorrectFormat = int.TryParse(groupId, out int stuGroupId);
                    if (isCorrectFormat)
                    {
                        List<Student> studentss = await studentService.GetAllWithGroupsAndEducations();
                        foreach (var studentGroup in student.StudentGroups)
                        {
                            var group = studentGroup.Group;

                            group.Id = stuGroupId;
                        }
                    }
                    await studentService.EditAsync(student);
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                    goto StudentId;

                }





            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add id");
                goto StudentId;


            }

        }
    }
}

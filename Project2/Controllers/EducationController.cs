using Domain.Models;
using Services.Services.Interfeices;
using Services.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project2.Helpers.Extensions;
using Repositories.Repositories;

namespace Project2.Controllers
{
    internal class EducationController
    {
        private readonly IEducationService _educationService;

        private readonly IGroupService groupService;

        private readonly IStudentService studentService;

        public EducationController()
        {
            _educationService = new EducationService();
            groupService=new GroupService();
            studentService=new StudentService();
        }

        public async Task Create()
        {
           List< Education> education1 = await _educationService.GetAllAsync();
            Console.WriteLine("Add name");
            NameEducation: string nameEducation = Console.ReadLine();
            if(!string.IsNullOrWhiteSpace(nameEducation))
            {
                if (!education1.Any(m => m.Name.Equals(nameEducation, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Add colour");
                ColourEducation: string colourEducation = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(colourEducation))
                    {
                        await _educationService.CreateAsync(new Education { Name = nameEducation, Colour = colourEducation });
                        ConsoleColor.Green.WriteConsole("Data successfuly created");

                    }
                    else
                    {

                        ConsoleColor.Red.WriteConsole("Add colour");
                        goto ColourEducation;
                    }

                }
                else
                {
                    ConsoleColor.Red.WriteConsole("This name education already exists, please select another name.");
                    goto NameEducation;
                }
            }              
            else
            {
                ConsoleColor.Red.WriteConsole("Add name");
                goto NameEducation;
            }
            
        }
        public async Task GetAll()
        {
           
            List<Education> educations = await _educationService.GetAllAsync();
            if(educations.Count==0)
            {
                ConsoleColor.Red.WriteConsole("Date not found, please add date.");
                await Create();
                

            }
            else
            {
                foreach (var item in educations)
                {
                    Console.WriteLine($" Id- {item.Id},Name- {item.Name}, Colour-{item.Colour}, CreatedDate- {item.CreatedDate}");
                }
            }

            
        }

        public async Task GetById()
        {
            Console.WriteLine("Add Id");
            EduId: string eduId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(eduId, out int id);
            if(isCorrectFormat )
            {
                try
                {
                    Education education = await _educationService.GetByIdAsync(id);

                    ConsoleColor.White.WriteConsole($" Id- {education.Id},Name- {education.Name}, Colour-{education.Colour}");

                }
                catch (Exception ex )
                {
                    ConsoleColor.Red.WriteConsole("Not found");
                    goto EduId;


                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add Id");
                goto EduId;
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
                    List<Education> educations = await _educationService.
                    GetAllWhitConditionAsync(m => m.Name.Trim().
                    Contains(searchText1.Trim()));
                        foreach (var item in educations)
                        {
                            Console.WriteLine($" Id- {item.Id}" +
                                $",Name- {item.Name}, Colour-{item.Colour}");
                        }
                  
                }
                 
           
                catch (Exception ex)
                {
                    ConsoleColor.Red.WriteConsole(ex.Message);
                    goto Text;
                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add text");
                goto Text;
            }

        }

        public async Task SortWithCreatedDate()
        {
            Console.WriteLine(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");
        Date: string date = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(date, out int eduDate);
            if (isCorrectFormat)
            { 
                if(eduDate==1)
                {
                    List<Education> educations = await _educationService.GetAllAsync();
                    var res = educations.OrderByDescending(m => m.CreatedDate).ToList();
                    foreach (var item in res)
                    {
                        Console.WriteLine($" Id- {item.Id},Name- {item.Name},Colour-{item.Colour} ,CreatedDate- {item.CreatedDate}");
                    }
                }
                if (eduDate == 2)
                {
                    List<Education> educations = await _educationService.GetAllAsync();
                    var res = educations.OrderBy(m => m.CreatedDate).ToList();
                    foreach (var item in res)
                    {
                        Console.WriteLine($" Id- {item.Id},Name- {item.Name},Colour-{item.Colour} ,CreatedDate- {item.CreatedDate}");
                    }

                }

                if(eduDate != 1 || eduDate!=2)
                {
                    ConsoleColor.Red.WriteConsole(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");
                    goto Date;

                }
            }
            ConsoleColor.Red.WriteConsole(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");
            goto Date;
        }

        public async Task Update()
        {
            Console.WriteLine("Add Id");
            eduId: string eduId=Console.ReadLine();
            bool isCorrectFormat=int.TryParse(eduId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    Education education = await _educationService.GetByIdAsync(id);
                    Console.WriteLine("Add new Name");
                NameEducation: string eduName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(eduName))
                    {
                        List<Education> education1 = await _educationService.GetAllAsync();

                        if (!education1.Any(m => m.Name.Equals(eduName, StringComparison.OrdinalIgnoreCase)))
                        {

                            education.Name = eduName;
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("This name education already exists, please select another name.");
                            goto NameEducation;
                        }
                    }
                    Console.WriteLine("Add new Colour");
                    string eduColour = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(eduColour))
                    {

                        education.Colour = eduColour;
                    }

                    await _educationService.EditAsync(education);
                    ConsoleColor.Green.WriteConsole("Data successfuly updated");
                }
                catch (Exception)
                {

                    ConsoleColor.Red.WriteConsole("Not found");
                    goto eduId;

                }

            }
            else
            {

                ConsoleColor.Red.WriteConsole("Add id");
                goto eduId;

            }
        }
            



        public async Task Delete()
    {
        Console.WriteLine("Add Id");
    EduId: string eduId = Console.ReadLine();
        bool isCorrectFormat = int.TryParse(eduId, out int id);
        if (isCorrectFormat)
        {
                try
                {
                    await _educationService.DelateAsync(id);
                    var data = await studentService.GetByIdAsync(id);
                    await studentService.DelateAsync(id);
                    ConsoleColor.Green.WriteConsole("Data successfuly deleted");
                }
                catch (Exception)
                {

                    ConsoleColor.Red.WriteConsole("Not found");
                    goto EduId;
                }
           
        }
        else
        {
            ConsoleColor.Red.WriteConsole("Add id");
            goto EduId;
        }
    }
        

        public async Task GetAllWithGroups()
        {
            List<Group> groups = await groupService.GetAllAsync();
            foreach (var item in groups)
            {
                Console.WriteLine($" Education name- {item.Education.Name}," +
                    $"Education colour- {item.Education.Colour}," +
                    $"Education id- {item.Education.Id}," +
                    $"Group Id- {item.Id},Group Name- {item.Name}," +
                    $"Group Create Date- {item.CreatedDate}");

            }
        }
    }
}

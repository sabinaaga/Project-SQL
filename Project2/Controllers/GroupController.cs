using Domain.Models;
using Project2.Helpers.Extensions;
using Services.Services;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    public class GroupController
    {
        private readonly IGroupService groupService;
        private readonly IEducationService eduService;


        public GroupController()
        {
            groupService = new GroupService();
            eduService = new EducationService();
        }
        public async Task Create()
        {
            List<Group> groups = await groupService.GetAllAsync();
            Console.WriteLine("Add name");
        NameGroup: string nameGroup = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nameGroup))
            {
                if (!groups.Any(m => m.Name.Equals(nameGroup, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine("Add capacity");
                capacityGroup: string capacityGroup = Console.ReadLine();

                    bool isCorrectformat = int.TryParse(capacityGroup, out int group);
                    if (isCorrectformat)

                    {
                        List<Education> education = await eduService.GetAllAsync();
                        foreach (Education educ in education)
                        {
                            ConsoleColor.White.WriteConsole($"Id- {educ.Id},Name-{educ.Name}");
                        }
                        ConsoleColor.White.WriteConsole("Add education Id");
                    eduGroup: string eduGroup = Console.ReadLine();
                        bool isCorrectFormat = int.TryParse(eduGroup, out int groupId);
                        if (isCorrectFormat)
                        {
                            await groupService.CreateAsync(new Group { Name = nameGroup, Capacity = group, EducationId = groupId });
                            ConsoleColor.Green.WriteConsole("Data successfuly created");

                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("Add Education Id");
                            goto eduGroup;
                        }
                    }
                    else
                    {
                        ConsoleColor.Red.WriteConsole("Add capacity");
                        goto capacityGroup;
                    }


                }
                else
                {
                    ConsoleColor.Red.WriteConsole("This name group already exists, please select another name.");
                    goto NameGroup;

                }


            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add name");
                goto NameGroup;
            }
        }

        public async Task FilterByEducationName()
        {
            Console.WriteLine("Add education name");
        NameGroup: string nameGroup = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nameGroup))
            {
                List<Group> groups = await groupService.GetAllWhitConditionAsync(m => m.Education.Name == nameGroup);
                foreach (var item in groups)
                {
                    Console.WriteLine($" Id- {item.Id},Name- {item.Name}, Capacity-{item.Capacity}, Education-{item.Education.Name}");
                }

            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add education name");
                goto NameGroup;
            }
        }

        public async Task GetAllWithEducationId()

        {
            Console.WriteLine("Add Id");
        NameGroup: string groupId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(groupId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    List<Group> groups = await groupService.GetAllWhitConditionAsync(m => m.Education.Id == id);
                    foreach (var item in groups)
                    {
                        Console.WriteLine($" Id- {item.Id},Name- {item.Name}, Capacity-{item.Capacity}, Education-{item.Education.Name}");
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message );
                    goto NameGroup;
                }
               

            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add Id");
                goto NameGroup;
            }


        }

        public async Task SortWithCapacity()
        {
            Console.WriteLine(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");

        groupCreatedDate: string groupDate = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(groupDate, out int groupCreatedDate);
            if (isCorrectFormat)
            {
                if (groupCreatedDate == 1)
                {
                    List<Group> groups = await groupService.GetAllAsync();
                    var res = groups.OrderByDescending(m => m.CreatedDate).ToList();
                    foreach (var item in res)
                    {
                        ConsoleColor.White.WriteConsole($" Id- {item.Id},Name- {item.Name},CreatedDate- {item.CreatedDate}");
                    }
                }
                if (groupCreatedDate == 2)
                {
                    List<Group> groups = await groupService.GetAllAsync();
                    var res = groups.OrderBy(m => m.CreatedDate).ToList();
                    foreach (var item in res)
                    {
                        ConsoleColor.White.WriteConsole($" Id- {item.Id},Name- {item.Name},CreatedDate- {item.CreatedDate}");
                    }

                }
                if (groupCreatedDate != 1 || groupCreatedDate != 2)
                {
                    ConsoleColor.Cyan.WriteConsole(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");
                    goto groupCreatedDate;


                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole(@"Add type of variety:
                                1-OrderByDescending
                                2-OrderByAscending");
                goto groupCreatedDate;
            }
        }

        public async Task GetAll()
        {
            List<Group> groups = await groupService.GetAllAsync();
            if (groups.Count == 0)
            {
                ConsoleColor.Red.WriteConsole("Date not found, please add date.");
                await Create();


            }

            foreach (var item in groups)
            {
                Console.WriteLine($" Id- {item.Id}," +
                    $"Name- {item.Name}, Capacity-{item.Capacity}," +
                    $" Education-{item.Education.Name}, " +
                    $"CreatedDate-{item.CreatedDate}");
            }
        }
        public async Task Delete()
        {

            Console.WriteLine("Add Id");
        groupId: string groupId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(groupId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    await groupService.DelateAsync(id);
                    ConsoleColor.Green.WriteConsole("Data successfuly deleted");

                }
                catch (Exception)
                {

                    ConsoleColor.Red.WriteConsole("Not found");
                    goto groupId;
                }
                

            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add id");
                goto groupId;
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
                    List<Group> groups = await groupService.GetAllWhitConditionAsync(m => m.Name.Trim().Contains(searchText1.Trim()));
                    foreach (var item in groups)
                    {
                        Console.WriteLine($" Id- {item.Id},Name- {item.Name}, Capacity-{item.Capacity}");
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

        public async Task GetById()
        {
            Console.WriteLine("Add Id");
        GroupId: string groupId = Console.ReadLine();
            bool isCorrectFormat = int.TryParse(groupId, out int id);
            if (isCorrectFormat)
            {
                try
                {
                    Group group = await groupService.GetByIdAsync(id);

                    ConsoleColor.White.WriteConsole($" Id- {group.Id},Name- {group.Name}, Capacity-{group.Capacity}, Education-{group.Education.Name}");

                }
                catch (Exception ex)
                {
                    ConsoleColor.Red.WriteConsole("Not found");
                    goto GroupId;


                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add Id");
                goto GroupId;
            }

        }

        public async Task Update()
        {
            Console.WriteLine("Add Id");
            GroupId: string grouupId = Console.ReadLine();
            bool correctFormat = int.TryParse(grouupId, out int id);
            if (correctFormat)
            {

                try
                {
                    Group group = await groupService.GetByIdAsync(id);
                    Console.WriteLine("Add new Name");
                NameGroup: string groupName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(groupName))
                    {
                        List<Group> groups = await groupService.GetAllAsync();

                        if (!groups.Any(m => m.Name.Equals(groupName, StringComparison.OrdinalIgnoreCase)))
                        {

                            group.Name = groupName;
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("This name group already exists, please select another name.");
                            goto NameGroup;
                        }
                    }
                    Console.WriteLine("Add capacity");
                    capacityGroup: string capacityGroup = Console.ReadLine();

                    bool isCorrectformat = int.TryParse(capacityGroup, out int groupSize);
                    if (isCorrectformat)

                    {

                                group.Capacity = groupSize;


                    }
                    await groupService.EditAsync(group);
                    ConsoleColor.Green.WriteConsole("Data successfuly updated");





                }
                catch (Exception ex)
                {

                    ConsoleColor.Red.WriteConsole("Not found");
                    goto GroupId;

                }

            }
            else
            {

                ConsoleColor.Red.WriteConsole("Add id");
                goto GroupId;

            }
        }
    }
}
   


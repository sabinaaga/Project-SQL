using Microsoft.Extensions.Options;
using Project2.Controllers;
using Project2.Helpers.Enums;
using Project2.Helpers.Extensions;

EducationController education = new EducationController();
GroupController groupController = new GroupController();
StudentController studentController = new StudentController();
UserController userController = new UserController();

//await userController.Register();
//await userController.Login();


while (true)
{

    Menu();
Options: string optionStr = Console.ReadLine();
    bool isCorrectFormatOptions = int.TryParse(optionStr, out int option);
    if (isCorrectFormatOptions)
    {
        switch (option)
        {
            case (int)MenuOptions.EducationCreate:
                await education.Create();
                break;
            case (int)MenuOptions.EducationGetAll:
                await education.GetAll();
                break;
            case (int)MenuOptions.EducationGetById:
                await education.GetById();
                break;
            case (int)MenuOptions.EducationSearch:
                await education.Search();
                break;
            case (int)MenuOptions.EducationUpdate:
                await education.Update();
                break;
            case (int)MenuOptions.EducationDelete:
                await education.Delete();
                break;
            case (int)MenuOptions.EducationGetAllWithGroups:
                await education.GetAllWithGroups();
                break;
            case (int)MenuOptions.EducationSortWithCreatedDate:
                await education.SortWithCreatedDate();
                break;
            case (int)MenuOptions.GroupCreate:
                await groupController.Create();
                break;
            case (int)MenuOptions.GroupGetAll:
                await groupController.GetAll();
                break;
            case (int)MenuOptions.GroupGetById:
                await groupController.GetById();
                break;
            case (int)MenuOptions.GroupSearch:
                await groupController.Search();
                break;
            case (int)MenuOptions.GroupUpdate:
                await groupController.Update();
                break;
            case (int)MenuOptions.GroupDelete:
                await groupController.Delete();
                break;
            case (int)MenuOptions.GroupFilterByEducationName:
                await groupController.FilterByEducationName();
                break;
            case (int)MenuOptions.GroupGetAllWithEducationId:
                await groupController.GetAllWithEducationId();
                break;
            case (int)MenuOptions.GroupSortWithCapacity:
                await groupController.SortWithCapacity();
                break;
            case (int)MenuOptions.StudentCreate:
                await studentController.Create();
                break;
            case (int)MenuOptions.StudentDelete:
                await studentController.Delete();
                break;
            case (int)MenuOptions.StudentGetAll:
                await studentController.GetAll();
                break;
            case (int)MenuOptions.StudentGetAllWithGroupsAndEducations:
                await studentController.GetAllWithGroupsAndEducations();
                break;
            case (int)MenuOptions.StudentGetById:
                await studentController.GetById();
                break;
            case (int)MenuOptions.StudentSearch:
                await studentController.Search();
                break;
            case (int)MenuOptions.StudentUpdate:
                await studentController.Update();
                break;
            default:
                ConsoleColor.Red.WriteConsole("Pleace select 1,2,3 or 4");
                goto Options;
        }


    }
    else
    {
        ConsoleColor.Red.WriteConsole("Options format wrong, pleace try agein");
        goto Options;
    }

}





static void Menu()
{
    ConsoleColor.Cyan.WriteConsole
      (@"Please sellect one option: 
         Education options:
       1-  EducationCreate
       2- EducationGetAll
       3- EducationGetById
       4- EducationSearch
       5- EducationUpdate
       6- EducationDelete
       7- EducationGetAllWithGroups
       8- EducationSortWithCreatedDate
         Groups options:
       9- GroupCreate
       10- GroupGetAll
       11- GroupGetById
       12- GroupSearch
       13- GroupUpdate
       14- GroupDelete
       15-GroupFilterByEducationName
       16- GroupGetAllWithEducationId
       17-GroupSortWithCapacity
         Students options:
       18- StudentCreate
       19- StudentDelete
       20- StudentGetAll
       21- StudentGetAllWithGroupsAndEducations
       22- StudentGetById
       23-StudentSearch
       24-StudentUpdate");

}


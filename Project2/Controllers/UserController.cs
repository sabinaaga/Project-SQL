using Domain.Models;
using Project2.Helpers.Extensions;
using Services.Services;
using Services.Services.Interfeices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Project2.Controllers
{
    public class UserController
    {
        private readonly IUserService userService;

        public UserController()
        {
            userService=new UserService();
        }

        public async Task Register()
        {
            List<User> users = await userService.GetAllAsync();
            ConsoleColor.White.WriteConsole("Add FullName");
            userFullName: string userFullName=Console.ReadLine();
            if(!string.IsNullOrWhiteSpace(userFullName))
            {
                if (!users.Any(m => m.FullName.Equals(userFullName, StringComparison.OrdinalIgnoreCase)))
                {
                    ConsoleColor.White.WriteConsole("Add UserName ");
                userName: string userName = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(userName))
                    {
                        if (!users.Any(m => m.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase)))
                        {
                            ConsoleColor.White.WriteConsole("Add Email ");
                        emailUser: string emailUser = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(emailUser) )
                            {
                                if (emailUser.Any(e => e == '@'))
                                {
                                    if (!users.Any(m => m.Email.Equals(emailUser, StringComparison.OrdinalIgnoreCase)))
                                    {

                                        ConsoleColor.White.WriteConsole("Add Password ");
                                    userPassword: string userPassword = Console.ReadLine();
                                        if (!string.IsNullOrWhiteSpace(userPassword))
                                        {
                                            if (!users.Any(m => m.Email.Equals(emailUser, StringComparison.OrdinalIgnoreCase)))
                                            {
                                                ConsoleColor.White.WriteConsole("Add Password again ");
                                                AgainPassword: string againPassword=Console.ReadLine();
                                                if(againPassword== userPassword)
                                                {
                                                    await userService.CreateAsync(new User { FullName = userFullName, Email = emailUser, UserName = userName, Password = userPassword });
                                                    ConsoleColor.Green.WriteConsole("Data succefly registered");

                                                }
                                                else
                                                {
                                                    ConsoleColor.Red.WriteConsole("Add Password again ");
                                                    goto AgainPassword;

                                                }


                                            }
                                            else
                                            {
                                                ConsoleColor.Red.WriteConsole("This userPassword alredy axsist, add another userPassword ");
                                                goto userPassword;
                                            }
                                        }
                                        else
                                        {
                                            ConsoleColor.Red.WriteConsole("Add Password ");
                                            goto userPassword;
                                        }
                                    }
                                    else
                                    {
                                        ConsoleColor.Red.WriteConsole("This emailUser alredy axsist, add another emailUser ");
                                        goto emailUser;

                                    }
                                }
                                else
                                {
                                    ConsoleColor.Red.WriteConsole("Add Email ");
                                    goto emailUser;
                                }
                            }
                            else
                            {
                                ConsoleColor.Red.WriteConsole("Add Email ");
                                goto emailUser;
                            }
                        }
                        else
                        {
                            ConsoleColor.Red.WriteConsole("This userName alredy axsist, add another username ");
                            goto userName;
                        }

                    }
                    else
                    {
                        ConsoleColor.Red.WriteConsole("Add UserName ");
                        goto userName;
                    }
                }
                else
                {
                    ConsoleColor.Red.WriteConsole("This userFullName alredy axsist, add another userFullName ");
                    goto userFullName;

                }
            }
            else
            {
                ConsoleColor.Red.WriteConsole("Add userFullName ");
                goto userFullName;
            }
        }

        public async Task GetAll()
        {

            List<User> users = await userService.GetAllAsync();
           
            
                foreach (var item in users)
                {
                    Console.WriteLine($" Id- {item.Id}," +
                        $"Name- {item.UserName}, " +
                        $"FullName-{item.FullName}, " +
                        $"Email- {item.Email}," +
                        $"Password -{item.Password}");
                }
            


        }

        public async Task Login()
        {
        passwordUser: ConsoleColor.White.WriteConsole("Add password ");
             string passwordUser =Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(passwordUser))
            {
                try
                {

                    ConsoleColor.White.WriteConsole("Add nameUser ");
                nameUser: string nameUser = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(nameUser))
                    {

                        User user = await userService.Login(nameUser, passwordUser);
                        if(user != null)
                        {
                            return;
                        }

                        
                    }
                    else
                    {
                        ConsoleColor.White.WriteConsole("Add nameUser");
                        goto nameUser;
                    }
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                    goto passwordUser;

                }
                                           
            }
            else
            {
                ConsoleColor.White.WriteConsole("Add password");
                goto passwordUser;
            }
        }

    }
}

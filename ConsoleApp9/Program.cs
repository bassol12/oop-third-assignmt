using ConsoleApp9.question_1;
using ConsoleApp9.Question_2;
using ConsoleApp9.Question_3;
using System;
using System.Net.Security;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region MCQ
            //1)To define a blueprint for a class
            //2)private
            //3)no
            //4)Yes, interfaces can inherit from multiple interfaces
            //5)
            //6)Yes
            //7)No, all members are implicitly public
            //8)To hide the interface members from outside access
            //9)No, interfaces cannot have constructors
            //10)By separating interface names with commas
            #endregion

            #region Question 1
            Circle circle = new Circle { Radius = 5 };
            Recctangle recctangle = new Recctangle { length = 5, width = 4 };
            circle.DisplayShapeInfo();
            recctangle.DisplayShapeInfo();
            #endregion

            #region Question 2
            IAuthenticationService authService = new BasicAuthenticationService();

            if (authService.AuthenticateUser("admin", "1234"))
            {
                Console.WriteLine("User authenticated successfully.");

                if (authService.AuthorizeUser("admin", "Admin"))
                {
                    Console.WriteLine("User authorized with Admin role.");
                }
                else
                {
                    Console.WriteLine("User is not authorized for this role.");
                }
            }
            else
            {
                Console.WriteLine("Authentication failed.");
            }
            #endregion

            #region Question 3
            INotificationService emailserves = new EmailNotificationService();
            emailserves.SendNotification("bassel.hassan", "hello bassol");
            INotificationService SMSserves = new SmsNotificationService();
            SMSserves.SendNotification("bassel.hassan", "hello bassol");
            INotificationService Pushserves = new PushNotificationService();
            Pushserves.SendNotification("bassel.hassan", "hello bassol");



            #endregion
        }
    }
}

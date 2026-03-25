public class StudentMenu
{
    public void Menu()
    {
        Console.WriteLine("Welcome to Amty College of Education....");

        Console.WriteLine("1. Register Student\n2. Get Student\n3. List of Students\n4.Search student by Registration Number.\n5.Update student.\n6.Delete student.\n7. Exit ");
        int option;

        while (!int.TryParse(Console.ReadLine(), out option))
        {
            Console.Write("Choose valid option! ");
        }

        bool run = true;

        StudentManager _studentManager = new StudentManager();

        while (run)
        {
            switch (option)
            {
                case 1:
                    _studentManager.CreateStudent();
                    Menu();
                    break;
                case 2:
                    _studentManager.ViewAllStudents();
                    Menu();
                    break;
                case 3:
                    _studentManager.RetrieveStudentByRegNumber();
                    Menu();
                    break;
                case 4:
                    _studentManager.UpdateStudent();
                    Menu();
                    break;
                case 5:
                    _studentManager.DeleteStudent();
                    Menu();
                    break;
                case 6:
                    Console.WriteLine("Good Bye! Thank you for visiting....");
                    return;

                default:
                    Console.WriteLine("Invalid option, try again.");
                    break;
                    // run = false;
                    //     break;
            }
        }
    }
}
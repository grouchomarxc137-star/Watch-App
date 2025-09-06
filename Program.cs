string[] watches;

// main program
mainMenu();

// main menu
void mainMenu()
{
  Console.WriteLine("---------------------------------------------------");
  Console.WriteLine(@"        Welcome to the Watch Management APP");
  Console.WriteLine("--------------------------------------------------------------");
  Console.WriteLine("Please choose an option by typing the corresponding number: ");
  Console.WriteLine("1.View Watches");
  Console.WriteLine("2.Add a watch");
  Console.WriteLine("3.Modify a watch");
  Console.WriteLine("4.Remove a watch");
  Console.WriteLine("5.Exit");
  Console.WriteLine("--------------------------------------------------------------");
  int choice = userChoice();
  if (choice == 5)
  {
    exitUser(choice);
  }
}

// user chooses an option
int userChoice()
{
  bool validChoice = false;
  int choice;
  validChoice = int.TryParse(Console.ReadLine(), out choice);
  while (!validChoice || choice < 1 || choice > 5)
  {
    Console.WriteLine("Invalid Choice! Type the corresponding number to your choice: ");
    Console.ReadLine();
    validChoice = int.TryParse(Console.ReadLine(), out choice);
  }
  return choice;
}


// user exits function
void exitUser(int choice)
{
  Console.WriteLine("Are you sure you want to exit? Y to exit: ");
  string choice_1 = Console.ReadLine();
  if (choice_1.ToLower() == "y")
  {
    Environment.Exit(0);
  }
  else
  {
    mainMenu();
  }
}




// view watch funtion
// add watch function
// modify watch function
// remove watch function
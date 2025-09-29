void Main()
{
    try
    {


        int inputOption = 0;


        Console.WriteLine("Please enter a valid option from below");
        Console.WriteLine("1. Hello in French?");
        Console.WriteLine("2. Hello in Spanish");
        Console.WriteLine("3. Hello in German");
        Console.WriteLine("4. Hello in Italian");
        Console.WriteLine("0. Exit Application");

        inputOption = Convert.ToInt32(Console.ReadLine());
        GetMessage(inputOption);


    }
    catch (Exception ex)
    {
        Console.WriteLine("Error code 01 - Error in main method", ex.Message);
    }
}

Main();

void GetMessage(int menuOption)
{
    try
    {
        if (menuOption == 1)
        {
            Console.WriteLine("Bonjour");
        }
        else if (menuOption == 2)
        {
            Console.WriteLine("Ola");
        }
        else if (menuOption == 3)
        {
            Console.WriteLine("Hallo");
        }
        else if (menuOption == 4)
        {
            Console.WriteLine("Ciao");
        }
        else 
            {
                Console.WriteLine("Goodbye");
            }

     }
    catch (Exception e)
    {
        Console.WriteLine("Error code 03 - error in getMessage Method");
    }
}


namespace Day4_practice;

class Program
{
    static void Main(string[] args)
    {
        /*Console.Write("Please, enter your name: ");
        string name = Console.ReadLine();
        Console.Write("Please, enter your age: ");
        int age = int.Parse(Console.ReadLine());
        Console.WriteLine($"Hello {name}! You are {age} years old."); */
        ////////////////////////////////////////////////////////////////////
        
        
        /*Console.Write("Please, enetr first number: ");
        float firstNumber = float.Parse(Console.ReadLine());
        Console.Write("Please, enetr second number: ");
        float secondNumber = float.Parse(Console.ReadLine());
        float addtion = firstNumber + secondNumber;
        float subtraction = firstNumber - secondNumber;
        float multiplication = firstNumber * secondNumber;
        float division = firstNumber / secondNumber;
        float reminder = firstNumber % secondNumber;
        Console.WriteLine("addition result: " + addtion); // (Arithmetic operators: +-*etc)
        Console.WriteLine("subtraction result: " + subtraction);
        Console.WriteLine("multiplication result: " + multiplication);
        Console.WriteLine("division result: " + division);
        Console.WriteLine("reminder: " + reminder);
        bool testresult = !(20<15); //True  (logic oprators: AND=> &&, OR=> ||, NOt=> !)
        Console.WriteLine(testresult); */
        ///////////////////////////////////////////////////////////////////////
        
        // Grading system
        /*Console.Write("Please, enter your degree: ");
        float degree = float.Parse(Console.ReadLine());
        if (degree < 0)
        {
            Console.WriteLine("You entered a wrong degree.");
        }
        else if (degree >= 0 && degree < 50)
        {
            Console.WriteLine("you failed");
        }
        else if (degree >= 50 && degree < 60)
        {
            Console.WriteLine("you passed with Grade: D");
        }
        else if (degree >= 60 && degree < 70)
        {
            Console.WriteLine("you passed with Grade: C");
        }
        else if (degree >= 70 && degree < 80)
        {
            Console.WriteLine("you passed with Grade: B");
        }
        else if (degree >= 80 && degree < 100)
        {
            Console.WriteLine("you passed with Grade: A");
        }*/
        
        ////////////////////////////////////////
        
        //switch statment 
        Console.WriteLine(" Welcome to Safa's Restaurant ");
        Console.WriteLine("1. Pizza - 3 OMR");
        Console.WriteLine("2. Burger - 2 OMR");
        Console.WriteLine("3. Pasta - 2.5 OMR");
        Console.WriteLine("4. Salad - 1.5 OMR");
        Console.Write("Enter the number of your choice:");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.WriteLine("You ordered Pizza - 3 OMR");
                break;
            case "2":
                Console.WriteLine("You ordered Burger - 2 OMR");
                break;
            case "3":
                Console.WriteLine("You ordered Pasta - 2.5 OMR");
                break;
            case "4":
                Console.WriteLine("You ordered Salad - 1.5 OMR");
                break;
            default:
                Console.WriteLine("Invalid choice, please pick a number from 1-4.");
                break;
        }
        
        
            
        
        


    }
}
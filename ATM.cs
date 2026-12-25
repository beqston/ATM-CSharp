// initial variables
using System.Reflection.Metadata;
const int LIMIT = 3;

decimal balance = 500m;
int PIN = 1234;
bool runProgram = true;
bool isAuh = true;
int counterTryEnterPin = 0;

// desicion

while (runProgram)
{
    if (isAuh)
    {
        bool isCorrect= EnterPIN(PIN, ref counterTryEnterPin);

        if (!isCorrect)
        {
            int count = LIMIT - counterTryEnterPin;
            PrintPINError(count);
            break;
        }
    }

    isAuh = false;

    int code = ChoiceOperation();

    switch (code)
    {
        case 0:
            runProgram = false;
            break;
        case 1:
            Console.WriteLine($"შენი ბალანსი შეადგენს: {balance}");
            break;
        case 2:
            AddCash(ref balance);
            break;
        case 3:
            WithdrawCash(ref balance);
            break;
         default:
            PrintOtherError();   
            break;
    }


}


WindowOperation();

// initial methotds
static bool EnterPIN(int PIN, ref int counter)
{
    bool isCorrect = false;
    while (counter < LIMIT)
    {
        Console.Write("გთხოვთ შეიყვანეთ PIN: ");
        string EnterYourPin = Console.ReadLine();
        bool isValidPIN = int.TryParse(EnterYourPin, out int enteredPIN);
        if (!isValidPIN || enteredPIN != PIN)
        {
            counter++;
            if (counter >= 3)
            {
                break;
            }
        }

        if(enteredPIN == PIN)
        {
            isCorrect = true;
            break;
        }
    }
    return isCorrect;
}

static void PrintPINError(int count)
{
    Console.WriteLine($"არასწორი PIN. დარჩა ცდა: {count}");
}

static int ChoiceOperation()
{
  WindowOperation();
  string inputText = InputValue();
  bool isValidText = int.TryParse(inputText, out int parsedInput);
    if (!isValidText)
    {
        Console.WriteLine("ასეთი მოქმედება არ არის");
    }
    return parsedInput;
}

static string InputValue()
{
    Console.Write("გთხოვთ შეიყვანეთ საჭირო ოპერაციის კოდი: ");
    string input = Console.ReadLine();
    return input;
}

static void WindowOperation()
{
    Console.WriteLine("1 - ბალანსი");
    Console.WriteLine("2 - თანხის შეტანა");
    Console.WriteLine("3 - თანხის გატანა");
    Console.WriteLine("0 - გასვლა");
}

static bool isValidOperation(string num)
{
    bool isValid = int.TryParse(num, out int _);
    if (!isValid)
    {
        return false;
    }
    return true;;
}

static void PrintOtherError()
{
    Console.WriteLine("ასეთი მოქმედება არ არის");
}

static void AddCash(ref decimal balance)
{
    bool isTryAgain = true;
    while (isTryAgain)
    {
        Console.Write("გთხოვთ შეიტანეთ სასურველი თანხა: ");
        string input = Console.ReadLine();
        bool isValid = int.TryParse(input, out int cash);
        if (!isValid || cash <= 0 || cash % 10 != 0) 
        {
            Console.WriteLine("გთხოვთ შეიყვანეთ ვალიდური თანხა!");
        }
        else
        {
            Console.WriteLine($"შენ შეიტანე ანგარიშზე {cash}₾");
            balance += cash;
            isTryAgain = false;
        }

        
    }
}


static void WithdrawCash(ref decimal balance)
{
    bool isTryAgain = true;
    while(isTryAgain){
        Console.Write("გთხოვთ გაიტანოთ სასურველი თანხა: ");
        string input = Console.ReadLine();
        bool isValid = int.TryParse(input, out int cash);

        if(!isValid || cash > balance || cash % 10 != 0)
        {
            Console.WriteLine("გთხოვთ შეიყვანეთ ვალიდური თანხა!");
        }
        else
        {
            balance-=cash;
            isTryAgain = false;
            Console.WriteLine($"შენ გაიტანე ანგარიშზე {cash}₾");
        }
    }
}


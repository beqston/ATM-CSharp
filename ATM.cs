// initial variables
const int LIMIT = 3;

decimal balance = 500m;
int PIN = 1234;
bool runProgram = true;
bool isAuh = false;
int counterTryEnterPin = 3;

// desicion

while (runProgram)
{
    if (!isAuh)
    {
        bool isCorrect= EnterPIN(PIN, ref counterTryEnterPin);

        if (!isCorrect)
        {
            break;
        }
        isAuh = true;
    }

    if (isAuh)
    {
        int code = ChoiceOperation();
        bool isValidCode = isValidOperation(code.ToString());

        if (!isValidCode)
        {
            break;
        }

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
}



// initial methotds
static bool EnterPIN(int PIN, ref int counter)
{
    bool isCorrect = false;
    while (counter > 0)
    {
        Console.Write("გთხოვთ შეიყვანეთ PIN: ");
        string EnterYourPin = Console.ReadLine();
        bool isValidPIN = int.TryParse(EnterYourPin, out int enteredPIN);
        if (!isValidPIN || enteredPIN != PIN)
        {
            counter--;
            if (counter == 0)
            {
                PrintPINError(counter);
                break;
            }
        }

        if(enteredPIN == PIN)
        {
            isCorrect = true;
            break;
        }
        else
        {
            PrintPINError(counter);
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
    string inputText = InputValue();
    bool isValidText = int.TryParse(inputText, out int parsedInput);

    if (!isValidText)
    {
        Console.WriteLine("ასეთი მოქმედება არ არის");
        return 0;
    }
    // WindowOperation();
    return parsedInput;
}

static string InputValue()
{
    Console.WriteLine("გთხოვთ შეიყვანეთ საჭირო ოპერაციის კოდი: ");
    WindowOperation();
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

        if(!isValid || cash > balance || cash % 10 != 0 || cash <=0)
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


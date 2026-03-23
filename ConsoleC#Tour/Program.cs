using ConsoleTour.StringUtils;
using ConsoleTour.NumberUtils;
using ConsoleTour.Fundamentals.TypeSystem;

// Com instruções de Top Level o .NET permite acessar o atributo args diretamente
//if (args.Length > 0)
//{
//    foreach (var arg in args)
//    {
//        Console.WriteLine($"Argument-{arg}");
//    }
//}
//else
//{
//    Console.WriteLine("Sem Argumentos :(");
//}

// Aparentemente o .NET tem um Package já com funções utéis para um CLI

namespace ConsoleTour.Program;
class Program
{
    const int LINE_SIZE = 80;

    static void Init(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Sem Argumento");
            return;
        }

        foreach (var arg in args)
        {
            Console.WriteLine($"Argument-{arg}");
        }
    }

    static void Main(string[] args)
    {
        Init(args);
        Printer.Line(LINE_SIZE);

        Console.WriteLine("\u001b[38;2;255;255;0m(ConsoleTour.StringUtils.Printer.HelloWorld)\u001b[0m Imprimindo 'Hello, World!'");
        Printer.Line(LINE_SIZE);
        Printer.HelloWorld();
        Printer.Line(LINE_SIZE);

        Console.WriteLine("\u001b[38;2;255;255;0m(ConsoleTour.NumberUtils.NumbersStudy.WorkWithIntegers)\u001b[0m Trabalhando operações aritméticas com os Inteiros. ");
        Printer.Line(LINE_SIZE);
        NumbersStudy.WorkWithIntegers();
        Printer.Line(LINE_SIZE);

        Console.WriteLine("\u001b[38;2;255;255;0m(ConsoleTour.NumberUtils.NumbersStudy.OrderPrecedence)\u001b[0m Entendendo a Ordem de Precedência nas Operações Aritméticas. ");
        Printer.Line(LINE_SIZE);
        NumbersStudy.OrderPrecedence();
        Printer.Line(LINE_SIZE);

#if DEBUG
        Console.WriteLine("Estamos em DEBUG!");
#else
        Console.WriteLine("Não estamos em DEBUG :(");
#endif
        Printer.Line(LINE_SIZE);

        Console.WriteLine("\u001b[38;2;255;255;0m(ConsoleTour.Fundamentals.TypeSystem.Overview)\u001b[0m Fundamentos de C#.");
        FundamentalsOverview.Init();
        Console.WriteLine(FundamentalsOverview.GetName(3));
        Printer.Line(LINE_SIZE);
        
        Console.WriteLine("\u001b[38;2;255;255;0m(ConsoleTour.Fundamentals.TypeSystem.Overview)\u001b[0m Records.");
        Records.Init();
    }
}
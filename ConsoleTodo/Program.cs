using ConsoleTodo;
using System.Globalization;

internal class Program
{
    const int LINE_SIZE = 80;
    public static void Main()
    {
        TodoManager todoManager = new();
        bool IsRunning = true;
        UserOption UserChoice = UserOption.IDLE;

        while (IsRunning)
        {
            Console.WriteLine(new String('=', LINE_SIZE));
            Console.WriteLine("Seja Bem Vindo Ao Seu Gerenciador de Tarefas");
            Console.WriteLine(new String('=', LINE_SIZE));

            var options = Enum.GetValues<UserOption>();
            for (int i = 0; i < options.Length; i++)
            {
                string capitalizeOption = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(options[i].ToString());
                Console.WriteLine($"{i,2} - {capitalizeOption}");
            }
            Console.WriteLine(new String('=', LINE_SIZE));
            Console.WriteLine("Qual sua Escolha? ");

            string? input = Console.ReadLine();

            if (Enum.TryParse<UserOption>(input, out UserOption userChoice))
                UserChoice = userChoice;
            else
            {
                Console.WriteLine("Opção Inválida.");
                return;
            }

            switch (UserChoice)
            {
                case UserOption.IDLE:
                    Console.WriteLine("Idle...");
                    continue;
                case UserOption.SHOW_TODOS:
                    Console.WriteLine("Mostrando Todos");
                    continue;
                case UserOption.EXIT:
                    Console.WriteLine("Saindo...");
                    IsRunning = false;
                    break;
            }
        
            Console.Clear();
        }
    }

    public enum UserOption
    {
        IDLE,
        SHOW_TODOS,
        EXIT,
    }
}

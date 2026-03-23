namespace ConsoleTour.Fundamentals.TypeSystem;

/*
 * Built-in types
 * bool     System.Boolean
 * byte     System.Byte
 * sbyte    System.SByte
 * char     System.Char
 * decimal  System.Decimal
 * double   System.Double
 * float    System.Single
 * int      System.Int32
 * uint     System.UInt32
 * nin      System.IntPtr
 * nuint    System.UIntPtr
 * long     System.Int64
 * ulong    System.UInt64
 * short    System.Int16
 * ushort   System.UInt16
 * object   System.Object
 * string   System.String
 * delegate System.Delegate
 * dynamic  System.Object *um objeto tipado em Runtime
 */
internal class FundamentalsOverview
{
    public static void Init()
    {
        int a = 5;
        int b = a + 2; //OK

        //bool test = true;

        //Error. Operator '+' cannot be applied to operands of type 'int' and 'bool'
        //int c = a + test;

        // Specifying Types in Variable
        // Deixei comentado algumas linhas só pro compilador não ficar
        // apontando como aviso
        //float temperatue;
        //string name;
        //FundamentalsOverview myClass;

        // Declarations with initializers (four examples):
        //char firstLetter = 'C';
        var limit = 3;
        int[] source = [0, 1, 2, 3, 4, 5];
        var query = from item in source
                    where item <= limit
                    select item;

        // Value Types
        // Basicamente é valor por parametro ou valor por referencia
        // Value Types são valores guardados na memoria em stack msm. Varia o tamanho. Na Stack.
        // References Types guardam apenas a ref da memoria na heap. Ocupa 1 byte. Na Heap.
        //byte MaxValueByte = byte.MaxValue; // 255
        //byte num = 0xA;                    // 10
        //int i = 5;
        //char c = 'Z';

        string s = "The answer is " + 5.ToString();
        // Outputs: "The answer is 5"
        Console.WriteLine(s);

        Type type = 12345.GetType();
        // Outputs: "System.Int32"
        Console.WriteLine(type);

        List<string> stringList = new List<string>();
        stringList.Add("String example");
        // compile time error adding a type other than a string
        //stringList.Add(4);
    }

    public static string GetName(int ID)
    {
        string[] names = ["Spencer", "Sally", "Doug", "Rodrigo"];
        
        if (0 < ID && ID < names.Length)
            return names[ID];
        else
            return String.Empty;
    }
}

public readonly struct Coords(int x, int y)
{
    public int X { get; init; } = x;
    public int Y { get; init; } = y;
}

// Esse é um exemplo de Enum que é usado na System.IO.FileMode
public enum FileMode
{
    CreateNew = 1,
    Create = 2,
    Open = 3,
    OpenOrCreate = 4,
    Truncate = 5,
    Append = 6
}


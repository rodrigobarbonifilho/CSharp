/*
 * ## When to use records
 * 
 * É recomendavel nos seguintes cenários
 * 
 * - Quer definir um Modelo de Dados que depende de equidade de valores
 * - Quer definir um Objeto nos quais os objetos são imutáveis
 */

namespace ConsoleTour.Fundamentals.TypeSystem;
public record Person(
    string FirstName,
    string LastName,
    string[] PhoneNumbers
);

public static class Records
{
    public static void Init()
    {
        var phoneNumbers = new string[2];
        Person person1 = new("Nancy", "Davolio", phoneNumbers);
        Person person2 = new("Nancy", "Davolio", phoneNumbers);
        Console.WriteLine(person1 == person2); // output: True

        person1.PhoneNumbers[0] = "555-1234";
        Console.WriteLine(person1 == person2); // output: True

        Console.WriteLine(ReferenceEquals(person1, person2)); // output: False
    }

}

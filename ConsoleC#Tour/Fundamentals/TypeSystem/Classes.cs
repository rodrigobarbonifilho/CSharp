namespace ConsoleTour.Fundamentals.TypeSystem
{
    internal class Classes
    {
        public static void Init()
        {
            Customer customer1 = new Customer();
            Customer customer2; // Não recomendando pq falha em Runtime ao tentar acessar
            Customer customer3 = new();
            Customer customer4 = customer3;

            //var p1 = new Person(); // Error! Required properties not set
            var p2 = new ClassPerson() { FirstName = "Rodrigo", LastName = "Barboni" };
        }
    }

    //[access modifier] - [class] - [identifier]
    internal class Customer
    {
        // Fields, properties, methods and events go here
    }

    public class Container
    {
        // Initialize capacity field to a default value of 10:
        private int _capacity;

        public Container(int capacity) => _capacity = capacity;
    }

    public class ClassPerson
    {
        public required string LastName { get; set; }
        public required string FirstName { get; set; }
    }

    public class Employee;

    public class Manager : Employee
    {
        // Employee fields, properties, methods and events are inherited
        // New Manager fields, properties, methods and events go here
    }
}

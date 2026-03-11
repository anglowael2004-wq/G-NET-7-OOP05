namespace sassion9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //What is an interface in C#? Why do we use interfaces instead of depending on concrete classes directly? Mention at least three benefits of using interfaces.
            //An interface in C# is a contract that defines a set of methods, properties, events, or indexers that a class or struct must implement.
            //It specifies what members a class must have, but it does not provide any implementation for those members.
            //Interfaces are used to achieve abstraction and to define capabilities that can be shared across different classes.
            //use  classes that implement the same interface to be treated as the same type, even if they are different classes. This promotes code reusability and flexibility.
            //Benefits of using interfaces: 
            //1. Abstraction: Interfaces allow you to define a contract for what a class should do, without specifying how it should do it. This promotes abstraction and separation of concerns.
            //2. Polymorphism: Interfaces enable polymorphism, allowing you to use different classes that implement the same interface interchangeably. This promotes code flexibility and extensibility.
            //3. Multiple Inheritance: C# does not support multiple inheritance of classes, but a class can implement multiple interfaces. This allows you to create more flexible and modular designs.

            #endregion
            #region question2
            //a_What is the problem with this design? Both interfaces have a method called Greet() — how does the class handle it currently?
            //The problem with this design is that the class implementing both interfaces will have a naming conflict because both interfaces have a method called Greet().
            //Currently, the class would not be able to compile because it does not know which Greet() method to implement. This is known as a method name collision.
            //b _How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?
            // explicit interface implementation can be used to resolve the naming conflict. This technique allows you to implement the methods of the interfaces separately, specifying which method belongs to which interface.
            //c_After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? Why or why not? How do you call each version
            //After applying the fix, you cannot call Greet() directly on a Translator object because the Greet() method is implemented explicitly for each interface.

            #endregion
            #region question3
            //Explain the difference between a shallow copy and a deep copy.When would you use each one? What is the risk of using a shallow copy when the object has reference - type fields ?
            //A shallow copy creates a new object but does not create copies of the objects that are referenced by the original object. Instead, it copies the references to those objects.
            //A deep copy, on the other hand, creates a new object and also creates copies of all the objects that are referenced by the original object.
            //You would use a shallow copy when you want to create a new object that shares the same references as the original object, and you do not need to modify the referenced objects independently.
            //You would use a deep copy when you want to create a new object that is completely independent of the original object, including all the objects that are referenced by it.
            //The risk of using a shallow copy when the object has reference-type fields is that if you modify the referenced objects through one of the copies, it will affect the other copy as well, since both copies share the same references. This can lead to unintended side effects and bugs in your code.
            #endregion
            #region `question4
            //dev_testing
            //qa_testing
            #endregion
            #region part2
            Cinma cinma = new Cinma();
            Ticket ticket1 = new Ticket("Movie A", 10.0m);
            Ticket ticket2 = new Ticket("Movie B", 12.5m);
            Ticket ticket3 = new Ticket("Movie C", 8.0m);
            ticket1.Book();
            ticket2.Book();
           ticket3 .Book();
            cinma.AddTicket(ticket1);
            cinma.AddTicket(ticket2);
            cinma.AddTicket(ticket3);
            cinma.PrintTickets();
            Ticket clonedTicket = (Ticket)ticket2.Clone();
         

            #endregion

        }
    }
}

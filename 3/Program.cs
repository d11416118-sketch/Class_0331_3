namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Person p = new Person(123, "AAA");

            Student s = new Student(123,"BBB",90);

            Console.WriteLine(p.Info());

            Console.WriteLine(s.StudentInfo());

            Console.WriteLine(s.Grade);


        }





    }
}

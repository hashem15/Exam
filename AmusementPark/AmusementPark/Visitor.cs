namespace AmusementPark;

public class Visitor
{
        public string Name { get; set; }
        public int Age { get; set; }

        public Visitor(string name, int age)
        {
            Name = name;
            Age = age;
        }
}
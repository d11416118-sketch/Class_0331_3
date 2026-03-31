using System;

public class Person
{
	public int Id;
	public string Name;

	public Person(int id,string n)
	{
		Id = id;
		Name = n;
	}

	public string Info()
	{
		return "編號" + Id + "\n" + Name ;
	}




}

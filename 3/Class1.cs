using System;

public class Student : Person
{
	private int Score;
	public Student(int id, string n, int s) : base(id, n)
	{
		Score = s;
	}


	public int Grade
	{
		get
		{
			return Score;	
		}
	}

	/*
	public Student()
	{
	

	}
	*/


	public string StudentInfo()
	{
		return "學號" + Id + "\n" +
			   "姓名:"	+ Name + "\n" +
			   "成績:"	+	Score;
	}
}

using System;
using System.Threading;				

class Countdown
{ 	
	static void Main()
	{
		Console.Write("Enter second to Countdown: ");
		int time = 
		int.Parse(Console.ReadLine());
		Console.WriteLine("\nCountdown started, Let's Goooooo!!...\n");
		
		while (time > 0 )
		{
			Console.WriteLine("Time left, you can do it!: " + time + " seconds");
			Thread.Sleep(1000);
			time--;
		 }
			Console.WriteLine("\nTime's up, YEHHEYYYY!!...");					  
	}
}

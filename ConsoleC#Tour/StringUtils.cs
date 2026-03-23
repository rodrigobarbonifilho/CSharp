//#!/usr/bin/env dotnet | (Shebang) Seria usado em sistemas unix para rodar /usr/bin/env ./HelloWorld.cs -> '> Hello, World!'
namespace ConsoleTour.StringUtils;

public class Printer
{
	public static void HelloWorld()
	{
		Console.WriteLine("Hello, World!");
	}

	public static void Line(int lineSize = 80)
	{
		var line = new String('=', lineSize);
		Console.WriteLine(line);
	}
}

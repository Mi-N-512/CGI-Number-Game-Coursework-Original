// See https://aka.ms/new-console-template for more information
using System;
class Program{
static void Main(){
    //var
    Random randomnum = new Random();
    int num1 = randomnum.Next(0,100);
    int num2 = randomnum.Next(0,100);
    string query = Environment.GetEnvironmentVariable("QUERY_STRING");
    //html
    Console.WriteLine("Content-Type: text/html\n");
    Console.WriteLine("<!DOCTYPE html>");
    Console.WriteLine("<html>");
    Console.WriteLine("<head>");
    Console.WriteLine("<meta http-equiv='Cache-Control' content = 'no-cache'>");
     Console.WriteLine("<title>Game</title>");
     Console.WriteLine("</head>");
      Console.WriteLine("<body>");
       Console.WriteLine("<h1>Click the larger value </h1>");

      //Else if for random num
      if (query == "result=right")
        {
            Console.WriteLine("<h2>Correct!</h2>");
            Console.WriteLine("<a href='/cgi-bin/game'>Play again</a>");
        }
        else if (query == "result=wrong")
        {
            Console.WriteLine("<h2>Wrong!</h2>");
            Console.WriteLine("<a href='/cgi-bin/game'>Try again</a>");
        }
        else
        {

            if (num1 > num2)
            {
                Console.WriteLine($"<a href='/cgi-bin/game?result=right'>{num1}</a>");
                Console.WriteLine("&nbsp;&nbsp;");
                Console.WriteLine($"<a href='/cgi-bin/game?result=wrong'>{num2}</a>");
            }
            else
            {
                Console.WriteLine($"<a href='/cgi-bin/game?result=wrong'>{num1}</a>");
                Console.WriteLine("&nbsp;&nbsp;");
                Console.WriteLine($"<a href='/cgi-bin/game?result=right'>{num2}</a>");
            }
        }
}
}

// See https://aka.ms/new-console-template for more information
using System.Linq;
int[] marks = new int[5];
int sum = 0;
float total = 500F;
for(int i = 0; i < marks.Length; i++)
{
    int mark =Convert.ToInt32 (Console.ReadLine());
    marks[i] = mark;
    sum += marks[i];
}
float percentage = (sum / total) * 100;
string grade;
Console.WriteLine (percentage.ToString ());
if(percentage > 90)
{
    grade = "A+";
}
else if(percentage > 80 &&  percentage <= 90)
{
    grade = "A";
}
else if(percentage > 70 && percentage <= 80)
{
    grade = "B";
}
else if (percentage>60 && percentage <= 70)
{
    grade = "C";
}
else if(percentage>50  && percentage <= 60)
{
    grade = "D";
}
else
{
    grade = "Fail";
}
Console.WriteLine($"marks obtained: {sum}\ntotal marks: {total}\npercentage= {percentage}");

using System;

class NumberCalculator
{
    public void ShowAndSum()
    {
        int Sum = 0;
        Console.WriteLine("กรอกจำนวนตัวเลข :");
        int Num = int.Parse(Console.ReadLine());
        for (int i = 1; i <= Num; i++)
        {
            Console.WriteLine(i );
            Sum = Sum + i;
        }
        Console.WriteLine("ผลรวม : {0}", Sum);
    }

    static void Main()
    {
        
        var show = new NumberCalculator();
        show.ShowAndSum();
    }
}
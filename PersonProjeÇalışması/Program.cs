using PersonProjeÇalışması;
using System;

class Program
{
    static void Main(string[] args)
    {
        person mert = new person("mert",24);
        Console.WriteLine(mert.getAd());

        student sevval = new student("şevval", 23, 158);
        Console.WriteLine(sevval.getAd() + "-" + sevval.getYas()+"-"+sevval.getOgrenciNo());

        teacher beyhan = new teacher("beyhan", 56, "matematik");
        Console.WriteLine(beyhan.getAd()+"-"+beyhan.getYas()+"-"+beyhan.getDers());
    }
}
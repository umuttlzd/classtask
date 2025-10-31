



while (true)
{
    Console.Write("Reng kodunu daxil edin(1-4):");
    int x = Convert.ToInt32(Console.ReadLine());
   
    
    if (x > 0 && x < 5)
    {
        ColorType z = (ColorType)x;
        Console.WriteLine(z);
        break;
    }
    else
    {
        Console.WriteLine("Uygun kodu daxil edin!");
    }
}


public enum ColorType
{ 
    Red=1,
    Green=2, 
    Blue=3, 
    Yellow=4,
}





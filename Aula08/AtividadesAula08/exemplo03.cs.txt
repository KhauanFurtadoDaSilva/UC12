double N1, N2, N3, N4, media;
 
Console.WriteLine("Digite suas notas separadas pela tecla enter: ");
N1 = double.Parse(Console.ReadLine());
N2 = double.Parse(Console.ReadLine());
N3 = double.Parse(Console.ReadLine());
N4 = double.Parse(Console.ReadLine());
 
media=(N1 + N2 + N3 + N4) / 4;
 
Console.WriteLine($"Sua média é {media}.");
int menuSelection;
Console.WriteLine("Bienvenue sur la calculatrice\n Pour choisir le calcul faites : \n 1) Addition\n 2) Soustraction\n 3) Division\n 4) Multiplication");

menuSelection = int.Parse(Console.ReadLine());

if (menuSelection == 1)
{
    Console.WriteLine("Faites votre addition : ");

    Console.WriteLine("Premier nombre : ");
    int a = int.Parse(Console.ReadLine());

    Console.WriteLine("Deuxième nombre : ");
    int b = int.Parse(Console.ReadLine());

    int c = a + b;
    Console.WriteLine("Voici :" + c);
}
else if (menuSelection == 2)
{
    Console.WriteLine("Faites votre soustraction : ");

    Console.WriteLine("Premier nombre : ");
    int a = int.Parse(Console.ReadLine());

    Console.WriteLine("Deuxième nombre : ");
    int b = int.Parse(Console.ReadLine());

    int c = a - b;
    Console.WriteLine("Voici :" + c);
}
else if (menuSelection == 3)
{
    Console.WriteLine("Faites votre division : ");

    Console.WriteLine("Premier nombre : ");
    int a = int.Parse(Console.ReadLine());

    Console.WriteLine("Deuxième nombre : ");
    int b = int.Parse(Console.ReadLine());

    int c = a / b;
    Console.WriteLine("Voici :" + c);
}
else if (menuSelection == 4)
{
    Console.WriteLine("Faites votre multiplication : ");

    Console.WriteLine("Premier nombre : ");
    int a = int.Parse(Console.ReadLine());

    Console.WriteLine("Deuxième nombre : ");
    int b = int.Parse(Console.ReadLine());

    int c = a * b;
    Console.WriteLine("Voici :" + c);
}
else
{
    Console.WriteLine("Entrée inconnue relancer le programme de calcul");
}
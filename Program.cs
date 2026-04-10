int[] doors = [1, 2, 3];
int[] anySentence = [0, 1, 2, 3];
Random random = new();
int realDoor = doors[random.Next(doors.Length)];
string[] sentences ={"Esa no es, cambia de puerta",
        "Escojiste la real, entra por esa",
        "Te has equivocado, esa conduce a la muerte",
        "Bien hecho, escojiste la puerta real" };

Console.WriteLine("Bienvenido al juego de escapar de la prisión");
Console.WriteLine("--------------------------------------------");
Console.WriteLine("Para escapar selecciona una puerta: ");
Console.WriteLine("1.  2.  3.");
int selectedDoor = int.Parse(Console.ReadLine());
Console.WriteLine("--------------------------------------------");
int selectSentence = anySentence[random.Next(anySentence.Length)];

Console.WriteLine(sentences[selectSentence]);
Console.WriteLine("Deseas cambiar tu decición? 1:Sí  2:No");
int changeDoor = int.Parse(Console.ReadLine());
Console.WriteLine("--------------------------------------------");
if (changeDoor == 2)
{
    if (selectedDoor == realDoor)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Saliste Libre!!! bien Hecho");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Moriste!!! jajajajajaja");
    }
}
else
{
    Console.WriteLine("Escoje otra puerta");
    int otherDoor = int.Parse(Console.ReadLine());

    if (otherDoor == realDoor)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Saliste Libre!!!");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Moriste!!!");
    }
}
Console.ResetColor();
Console.ReadKey();
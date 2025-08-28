using snh.Homework.AdoDotNet;

Adodotnetservice ado = new Adodotnetservice();


Console.WriteLine("Data is reading ");
Console.WriteLine();
ado.ReadTbl();

Console.WriteLine("Data is creating");
Console.WriteLine();
ado.CreateTbl();

Console.WriteLine("Data is updating");
Console.WriteLine();
ado.update();

Console.WriteLine("Data is deleting");
Console.WriteLine();
ado.delete();

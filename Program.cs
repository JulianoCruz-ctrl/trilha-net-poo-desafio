using DesafioPOO.Models;

Nokia n1 = new Nokia("12466774422","S20","1234321",128);
n1.Ligar();
n1.ReceberLigacao();
n1.InstalarAplicativo("instagram");

Console.WriteLine("\n");

Iphone s1 = new Iphone("1252146114","18 pro max","5631541",256);
s1.Ligar();
s1.ReceberLigacao();
s1.InstalarAplicativo("telegram");
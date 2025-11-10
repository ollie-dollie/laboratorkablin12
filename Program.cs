Console.WriteLine("Введите строку:)");
string str = Console.ReadLine();
string reversed = "";
for (int i = str.Length - 1; i >= 0; i--)
{
    reversed += str[i];
}
Console.WriteLine(reversed);
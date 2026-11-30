
void showMenu(){
    Console.WriteLine("--Calculadora--");
    Console.WriteLine("Operações:");
    Console.WriteLine("Soma (+)");
    Console.WriteLine("Subtração (-)");
    Console.WriteLine("Multiplicação (*)");
    Console.WriteLine("Divisão (/)");
    Console.WriteLine("Raíz (r)");
    Console.WriteLine("Potência (p)");
}
void Main()
{
    List<char> allowedOptions = ['+', '-', '*', '/', 'p', 'r'];
do 
    {
       showMenu();
       
       Console.WriteLine("Escolha a operação: ");
       char operacao = char.Parse(Console.ReadLine()!);
       if (!allowedOptions.Contains(operacao))
        {
            Console.WriteLine("operacao invalida");
            Thread.Sleep(2000);
            Console.Clear();
            continue;
        }
        if (operacao == 'r')
        {
            Console.WriteLine("Informe o número do qual deseja obter a raíz");
            double n1 = double.Parse(Console.ReadLine()!);
            double resultado = Calculadora.Calcular(n1, 0, operacao);
            Console.WriteLine($"A raíz quadrada de {n1} é {resultado}");
            Thread.Sleep(2000);
            Console.Clear();
            continue;
        } else{
        Console.WriteLine("Informe o primeiro número: ");
            double n1 = double.Parse(Console.ReadLine()!);
        Console.WriteLine("Informe o segundo número: ");
            double n2 = double.Parse(Console.ReadLine()!);
        double resultado = Calculadora.Calcular(n1, n2, operacao);
        Console.WriteLine($"o resultado de {n1} {operacao } {n2} é {resultado}");
        Thread.Sleep(2000);
        Console.Clear();
        continue;
        }

    } while (true);
}

Main();
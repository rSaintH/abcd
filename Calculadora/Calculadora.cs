using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;

public class Calculadora
{
    public static double Calcular(double n1, double n2, char operacao)
    {
        double resultado = 0;
        switch (operacao)
        {
            case '+':
                resultado = Somar(n1, n2);
                break;
            case '-':
                resultado = Subtrair(n1, n2);
                break;
            case '/':
                resultado = Dividir(n1, n2);
                break;
            case '*':
                resultado = Multiplicar(n1, n2);
                break;
            case 'p':
                resultado = Potencia(n1, n2);
                break;
            case 'r': 
                resultado = Raiz(n1);
                break;
            default: 
                Console.WriteLine("Operacao inválida"); break;

        }
        return resultado;
        
    }

    private static double Somar(double a,double b)
        {
            return a + b;
        }
    private static double Subtrair(double a, double b)
    {
        return a - b;
    }

    private static double Multiplicar(double a, double b)
    {
        return a * b;

    }

    private static double Dividir(double a, double b)
    {
        return a / b;
    }

    private static double Raiz(double a)
    {
        return Math.Pow(a, 0.5);
    }

    private static double Potencia(double a, double b)
    {
        return Math.Pow(a, b);
    }
}

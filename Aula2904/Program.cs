using System;
using System.Globalization;

namespace Auala2904;

public class Program
{
    /*
    public static void MostrarMensagem()
    {
        Console.WriteLine("Olá mundo");
        Console.WriteLine("Bem-vindo à aula de C#");
    }

    public static void MostrarOutraMensagem()
    {
        MostrarMensagem();
    }

    public static int MostrarNumeros()
    {
        return int.Parse("1");
        //Outra forma de retornar um número seria:
        // return 1;
    }


    public static string MostrarTexto()
    {
        return "Olá mundo";
    }

    public static double Soma(double a, double b)
    {
        return a + b;
    }

    public static double Subtracao(double a, double b)
    {
        return a - b;
    }


    public static double Multiplicacao(double a, double b)
    {
        return a * b;
    }

    public static double Divisao(double a, double b)
    {
        return a / b;
    }

    public static double RestoDivisao(double a, double b)
    {
        return a % b;
    }

    public static void Main()
    {
        // Formas de chamar um metodo:
        /*
        MostrarMensagem();
        MostrarOutraMensagem();
        int num = MostrarNumeros();
        Console.WriteLine(num);
        Console.WriteLine(MostrarTexto());

     */

        //double a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        //double b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

    

        //// Parametros :

        //Console.WriteLine("Soma: " + Soma(a, b));
        //Console.WriteLine("Subtração" + Subtracao(a, b));
        //Console.WriteLine("Multiplicação" + Multiplicacao(a, b));
        //Console.WriteLine("Divisão" + Divisao(a, b));
        //Console.WriteLine("Resto da Divisão" + RestoDivisao(a,b));



        /*
            Exercicio: Crie um programa que funcione como uma calculadora simples;

            Utilizando metodos de cálculos aritméticos que já criamos
            Faça um menu com opções, exemplo:

            1- Soma
            2- Subtração
            3- Multiplicação
            4- Divisão
            5- Resto da divisão
        */

    public static double Soma(double a, double b)
    {
        return a + b;
    }

    public static double Subtracao(double a, double b)
    {
        return a - b;
    }
    
    public static double Multiplicacao(double a, double b)
    {
        return a * b;
    }

    public static double Divisao(double a, double b)
    {
        return a / b;
    }

    public static double RestoDivisao(double a, double b)
    {
        return a % b;
    }

    public static void Main ()
    {
        Console.WriteLine("==== Calculadora Simples ===");
        
        Console.WriteLine
("1 - Soma");
        Console.WriteLine("2 - Subtração");
        Console.WriteLine("3 - Multiplicação");
        Console.WriteLine("4 - Divisão");
        Console.WriteLine("5 - Resto da divisão");
        Console.Write("Opção: ");

        int opcao = int.Parse(Console.ReadLine());

        Console.Write("Digite o primeiro número: ");
        double a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.Write("Digite o segundo número: ");
        double b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Console.WriteLine("Resultado da soma: " + Soma(a, b));
                break;

            case 2:
                Console.WriteLine("Resultado da subtração: " + Subtracao(a, b));
                break;

            case 3:
                Console.WriteLine("Resultado da multiplicação: " + Multiplicacao(a, b));
                break;

            case 4:
                if (b != 0)
                    Console.WriteLine("Resultado da divisão: " + Divisao(a, b));
                else
                    Console.WriteLine("Erro: divisão por zero não é permitida.");
                break;

            case 5:
                Console.WriteLine("Resto da divisão: " + RestoDivisao(a, b));
                break;

            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }





}


}
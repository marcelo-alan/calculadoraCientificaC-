using System;
namespace calculadora
{
   class Program
    {
            public static void Main()
        {
            float num1, num2, resultado;
            int opcao;
            bool continuar = true;

            do
            {
                Console.WriteLine("===== CALCULADORA =====");
                Console.WriteLine("Escolha qual tipo de operação você deseja realizar!");
                Console.WriteLine("1- Para Somar (+)");
                Console.WriteLine("2 - Para Subtrair(-)");
                Console.WriteLine("3- Para Multiplicar(*)");
                Console.WriteLine("4 - Para Dividir(/)");
                Console.WriteLine("0 - Para sair");
                Console.WriteLine("Digite sua opção: ");
                opcao = int.Parse(Console.ReadLine());

                if(opcao == 0)
                    {
                        continuar = false;
                        Console.WriteLine("Encerrando o programa.....");
                        break;
                    }

                        Console.WriteLine("===== Somar =====");
                        Console.WriteLine("Digite o primero número: ");
                        num1 = float.Parse(Console.ReadLine());
                        Console.WriteLine("Digite o segundo número: ");
                        num2 = float.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        resultado = num1 + num2;
                        Console.WriteLine("A soma dos valores é: " + resultado);
                        break;
                    case 2:
                        resultado = num1 - num2; 
                        Console.WriteLine("A Subtração dos valores é: " + resultado);
                        break;
                    case 3:

                        resultado = num1 * num2;
                        Console.WriteLine("A Multiplicação dos valores é: " + resultado);
                        break;
                    case 4:
                        if(num2 != 0)
                        {
                            resultado = num1 / num2;
                            Console.WriteLine("A Divisâo dos valores é: " + resultado);
                        }
                        else
                        {
                            Console.WriteLine("Erro!! divisão por zero.");
                        }
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }while(continuar);
        
        }
    }
}
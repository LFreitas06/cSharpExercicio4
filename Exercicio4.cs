using System;

class Exercicio4
{
    static void Main(string[] args)
    {

        const int senhaCorreta = 2002;
        int senha;

        do
        {
            Console.WriteLine("Digite a senha:");
            senha = int.Parse(Console.ReadLine());

            if (senha == senhaCorreta)
            {
                Console.WriteLine("Acesso Permitido");
            }
            else
            {
                Console.WriteLine("Senha Invalida");
            }
        } while (senha != senhaCorreta);
  
  
    }
}
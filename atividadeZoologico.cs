using System;

namespace atividadeZoologico
{

    interface Izoologico
    {
        void EmitirSom();

    }

    class Leao : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("O leao faz roaarrr ");
        }
    }

    class Bode : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o verdadeiro bode (GOAT) é o cr7 siuuuuuuuuu");
        }
    }

    class Ovelha : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("a ovela faz béééé");
        }
    }

    class Porco : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o porco faz oink oink");
        }
    }
    class Vaca : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("a vaca faz muuuuu");
        }
    }

    class Cachorro : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o cachorro faz au au auuuu au au");
        }
    }


    class Cavalo : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o cavalo faz iiirrrr");
        }
    }

    class Gato : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o gato faz miau miau");
        }
    }

    class Gorila : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o gorila faz uhuhu haha ");
        }
    }

    class Leopardo : Izoologico
    {
        public void EmitirSom()
        {
            Console.WriteLine("o leopardo faz grrrr");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {

            Leopardo leopardo = new Leopardo();
            Gorila gorila = new Gorila();
            Leao leao = new Leao();
            Bode bode = new Bode();
            Ovelha ovelha = new Ovelha();
            Porco porco = new Porco();
            Cachorro cachorro = new Cachorro();
            Vaca vaca = new Vaca();
            Cavalo cavalo = new Cavalo();
            Gato gato = new Gato();




            Console.Write("Bem vindo ao ZOOLOGIO \n 1 - leao\n 2 - bode\n 3 - ovelha\n 4 - porco\n 5 - vaca\n 6 - cachorro \n 7 - cavalo \n 8 - gato \n 9 - gorila \n 10 - Leopardo  ");

            Console.Write("Digite um número (1 a 10): ");
            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    leao.EmitirSom();
                    break;

                case 2:
                    bode.EmitirSom();
                    break;

                case 3:
                    ovelha.EmitirSom();

                    break;
                case 4:
                    porco.EmitirSom();
                    break;

                case 5:
                    vaca.EmitirSom();
                    break;

                case 6:
                    cachorro.EmitirSom();
                    break;

                case 7:
                    cavalo.EmitirSom();
                    break;

                case 8:
                    gato.EmitirSom();
                    break;

                case 9:
                    gorila.EmitirSom();
                    break;

                case 10:
                    leopardo.EmitirSom();
                    break;

                default:
                    Console.WriteLine("Nao temos esse animal no zoologico");
                    break;
            }

        }
    }
}
using Cap07_Ex01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace Cap07_Ex01
{
    class Caluno
    {
        public string NOME;
        public float[] NOTA = new float[4];
        public float MEDIA;
        public float CalcMedia()
        {
            byte I;
                float SOMA, MEDIA;
            SOMA = 0;
            for (I = 0; I <=3; I++)
            {
                SOMA = SOMA + NOTA[I];
            }
            MEDIA = SOMA / 4;
            return MEDIA;

        }
    }
}

namespace Cap07_EX01
{
    class Program
    {
        static void Main(string[] args)
        {
            Caluno ALUNO = new Caluno();
            Console.Write("Entre o nome do aluno ..:");
            ALUNO.NOME = Console.ReadLine();
            Console.WriteLine();
            Console.WriteLine("Informe as notas do aluno:");
            Console.WriteLine();
            for (int I = 0; I <=3; I++)
            {
                Console.Write("{0}a. nota ...: ", I + 1);
                Console.WriteLine("{0,5,:0.00}", ALUNO.NOTA[I]);
            }
            Console.WriteLine();
            Console.WriteLine("Média .......: {0,5:0.00}", ALUNO.CalcMedia());

            Console.WriteLine();
            Console.Write("Tecle algo para encerrar...");
            Console.ReadKey();
    
        }

    }
}
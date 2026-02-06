using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_POO_01
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            Aluno aluno1 = new Aluno();

            aluno1._nome = "Alessandra Marques";
            aluno1._cpf = "753.951.456-88";
            aluno1._dataNasc = new DateTime(2006, 02, 04);
            aluno1._numeroMatricula = "202602001";
            aluno1.n1 = 5;
            aluno1.n2 = 3;
            aluno1.n3 = 4;
            aluno1.CalcularMedia();

            Aluno aluno2 = new Aluno();

            aluno2._nome = "Alan";
            aluno2._cpf = "456.852.789-44";
            aluno2._dataNasc = new DateTime(2006, 02, 04);
            aluno2._numeroMatricula = "202602002";
            aluno2.n1 = 9;
            aluno2.n2 = 7;
            aluno2.n3 = 10;
            aluno2.CalcularMedia();

            List <Aluno> lista = new List<Aluno>();
            lista.Add(aluno1);
            lista.Add(aluno2);

            /*
            Veiculo veiculo1 = new Veiculo();
            veiculo1._placa = "NDC-4587";
            veiculo1._modelo = "Strada Endurance";
            veiculo1._anoFabricacao = new DateTime(2020);
            veiculo1._valorBase = 52000;
            veiculo1._categoria = "Caminhonete";
            */
        }
    }
}

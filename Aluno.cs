using System;

public class Aluno
{
    public string _nome;
    public string _cpf;
    public DateTime _dataNasc;
    public string _numeroMatricula;
    public double n1,n2, n3;

    public void CalcularMedia()
    {
        double media = (n1 + n2 + n3) / 3;
        Console.WriteLine($"A média do {_nome} é {media}");
    }
}
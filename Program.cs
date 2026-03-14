using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ATIVIDADE: O RESTAURANTE ASSÍNCRONO ===\n");

        // 1 - Verbo HTTP correto
        Console.WriteLine("1) Método HTTP correto para cadastrar um livro:");
        Console.WriteLine("Resposta: POST");
        Console.WriteLine("Motivo: POST é utilizado para enviar dados ao servidor e criar um novo recurso.\n");

        // 2 - JSON corrigido
        string jsonCorreto = @"
        {
            ""titulo"": ""Sistemas Distribuídos"",
            ""autor"": ""Andrew Tanenbaum"",
            ""edicao"": 4,
            ""disponivel"": true
        }";

        Console.WriteLine("2) JSON corrigido:");
        Console.WriteLine(jsonCorreto);

        // Desserializando JSON para objeto C#
        Livro livro = JsonSerializer.Deserialize<Livro>(jsonCorreto);

        Console.WriteLine("\nDados convertidos para objeto C#:");
        Console.WriteLine($"Titulo: {livro.Titulo}");
        Console.WriteLine($"Autor: {livro.Autor}");
        Console.WriteLine($"Edicao: {livro.Edicao}");
        Console.WriteLine($"Disponivel: {livro.Disponivel}\n");

        // 3 - Status Code correto
        Console.WriteLine("3) Código HTTP quando o livro não existe:");
        Console.WriteLine("Resposta: 404 Not Found");
        Console.WriteLine("Motivo: o recurso solicitado não foi encontrado no servidor.\n");

        // Parte arquitetural
        Console.WriteLine("4) Pensamento Arquitetural:");

        bool bancoDeDadosFuncionando = false;

        if (!bancoDeDadosFuncionando)
        {
            Console.WriteLine("Status retornado pela API: 500 Internal Server Error");
            Console.WriteLine("Justificativa:");
            Console.WriteLine("Se o banco de dados caiu, o problema é interno do servidor.");
            Console.WriteLine("A API não conseguiu processar a requisição devido a uma falha interna.");
            Console.WriteLine("Portanto o código correto é 500 e não 404.");
        }
    }
}

class Livro
{
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Edicao { get; set; }
    public bool Disponivel { get; set; }
}

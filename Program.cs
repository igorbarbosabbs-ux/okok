using System.Security.Cryptography.X509Certificates;

List<string> produtos = new List<string>();

produtos.Add("Hamburguer Especial");
produtos.Add("Batata Rustica");
produtos.Add("Refrigerante Artesanal");


foreach (string p in produtos)
{
    Console.WriteLine(p);
}

produtos.Insert(0,"Pizza Quatros Queijos");

produtos.Remove("Refrigerante Artesanal");

bool existe = produtos.Contains("Batata Rustica");

int posicao = produtos.IndexOf("Pizza Quatros Queijos");
Console.WriteLine(posicao);

//Resultado => 1

for (int i = 0; i < produtos.Count; i++)
{
    Console.WriteLine(produtos[i]);
}

Console.WriteLine("--- GERENCIADOR DE CATALOGO---\n");

for (int i = 0; i < produtos.Count; i++)
{
    Console.WriteLine(produtos[i]);
}
Console.WriteLine("Menu Inicial:");

Console.WriteLine();


Console.WriteLine("/nMenu Atualizado:");
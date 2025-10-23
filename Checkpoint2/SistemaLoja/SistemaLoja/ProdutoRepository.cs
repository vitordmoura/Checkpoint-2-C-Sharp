using Microsoft.Data.SqlClient;

namespace SistemaLoja.Lab12_ConexaoSQLServer;

public class ProdutoRepository
{
    public void ListarTodosProdutos()

    // EXERCÍCIO 1:
    // TODO: Implemente a listagem de produtos
    // Dica: Use ExecuteReader e while(reader.Read())

    {
        string sql = "SELECT Id, Nome, Preco, Estoque FROM Produtos";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n📦 Lista de Produtos:\n");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Nenhum produto encontrado.");
                        return;
                    }

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nome = reader.GetString(1);
                        decimal preco = reader.GetDecimal(2);
                        int estoque = reader.GetInt32(3);

                        Console.WriteLine($"{id} | {nome} | R$ {preco:F2} | Estoque: {estoque}");
                    }

                    Console.WriteLine("\n Fim da listagem de produtos.\n");
                }
            }
        }

    }

    // EXERCÍCIO 2: Inserir novo produto
    public void InserirProduto(Produto produto)
    {
    // TODO: Implemente a inserção de produto
    // IMPORTANTE: Use parâmetros para evitar SQL Injection!

        string sql = "INSERT INTO Produtos (Nome, Preco, Estoque, CategoriaId) " +
                    "VALUES (@Nome, @Preco, @Estoque, @CategoriaId)";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Adicione os parâmetros
                    cmd.Parameters.AddWithValue("@Nome", produto.Nome); // Nome 
                    cmd.Parameters.AddWithValue("@Preco", produto.Preco); // Preço
                    cmd.Parameters.AddWithValue("@Estoque", produto.Estoque); // Quantidade estoque
                    cmd.Parameters.AddWithValue("@CategoriaId", produto.CategoriaId); // Categoria 

                    // Execute o comando
                    int linhasAfetadas = cmd.ExecuteNonQuery(); // Executa a inserção

                    if (linhasAfetadas > 0)
                        Console.WriteLine($"Produto \"{produto.Nome}\" inserido com sucesso!");
                    else
                        Console.WriteLine("enhum produto foi inserido.");
            }
        }
    }

    // EXERCÍCIO 3: Atualizar produto
    public void AtualizarProduto(Produto produto)
    {
        // Implemente a atualização de produto
        // Dica:UPDATE Produtos SET ... WHERE Id = @Id

        string sql = "UPDATE Produtos SET " +
                    "Nome = @Nome, " +
                    "Preco = @Preco, " +
                    "Estoque = @Estoque " +
                    "WHERE Id = @Id";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", produto.Nome); // Novo nome do produto
                    cmd.Parameters.AddWithValue("@Preco", produto.Preco); // Novo preço
                    cmd.Parameters.AddWithValue("@Estoque", produto.Estoque);// Novo estoque
                    cmd.Parameters.AddWithValue("@Id", produto.Id);// ID do produto atualizado

                    int linhasAfetadas = cmd.ExecuteNonQuery(); 

                    if (linhasAfetadas > 0)
                        Console.WriteLine($"Produto #{produto.Id} atualizado com sucesso!");
                    else
                        Console.WriteLine($"Nenhum produto foi atualizado. Verifique se o ID existe.");
                }
            }
    }

    // EXERCÍCIO 4: Deletar produto
    public void DeletarProduto(int id)
    {
        string sqlVerificacao = "SELECT COUNT(*) FROM PedidoItens WHERE ProdutoId = @Id";

        // SQL para deletar o produto
        string sqlDelete = "DELETE FROM Produtos WHERE Id = @Id";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            // Verificação de pedidos
            using (SqlCommand cmdVerifica = new SqlCommand(sqlVerificacao, conn))
            {
                cmdVerifica.Parameters.AddWithValue("@Id", id);
                int vinculos = (int)cmdVerifica.ExecuteScalar();

                if (vinculos > 0)
                {
                    Console.WriteLine($" Produto #{id} não pode ser excluído: está vinculado a pedidos.");
                    return;
                }
            }

            using (SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn))
            {
                cmdDelete.Parameters.AddWithValue("@Id", id);
                int linhasAfetadas = cmdDelete.ExecuteNonQuery();

                if (linhasAfetadas > 0)
                    Console.WriteLine($"Produto #{id} excluído com sucesso!");
                else
                    Console.WriteLine($"Nenhum produto foi excluído. Verifique se o ID existe.");
            }
        }
    }

    // EXERCÍCIO 5: Buscar produto por ID
    public Produto BuscarPorId(int id)
    {

        string sql = "SELECT * FROM Produtos WHERE Id = @Id";
        Produto produto = null;

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id); // Parâmetro para evitar SQL Injection

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        produto = new Produto
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Nome = reader["Nome"].ToString(),
                            Preco = Convert.ToDecimal(reader["Preco"]),
                            Estoque = Convert.ToInt32(reader["Estoque"]),
                            CategoriaId = Convert.ToInt32(reader["CategoriaId"]),
                            DataCadastro = Convert.ToDateTime(reader["DataCadastro"])
                        };
                    }
                }
            }
        }

        return produto;
    }

    // EXERCÍCIO 6: Listar produtos por categoria
    public void ListarProdutosPorCategoria(int categoriaId)
    {
        string sql = @"SELECT p.Id, p.Nome, p.Preco, p.Estoque, c.Nome as NomeCategoria 
                    FROM Produtos p
                    INNER JOIN Categorias c ON p.CategoriaId = c.Id
                    WHERE p.CategoriaId = @CategoriaId";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CategoriaId", categoriaId); // Parâmetro para evitar SQL Injection

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\n Produtos da Categoria #{categoriaId}:\n");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Nenhum produto encontrado para esta categoria.");
                        return;
                    }

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nome = reader.GetString(1);
                        decimal preco = reader.GetDecimal(2);
                        int estoque = reader.GetInt32(3);
                        string nomeCategoria = reader.GetString(4);

                        Console.WriteLine($"{id} | {nome} | R$ {preco:F2} | Estoque: {estoque} | Categoria: {nomeCategoria}");
                    }

                    Console.WriteLine("\n Fim da listagem.\n");
                }
            }
        }
    }

    // DESAFIO 1: Buscar produtos com estoque baixo
    public void ListarProdutosEstoqueBaixo(int quantidadeMinima)
{
    // TODO: Liste produtos com estoque menor que quantidadeMinima
    // Mostre um alerta visual para chamar atenção

    string sql = @"SELECT p.Id, p.Nome, p.Estoque, c.Nome AS Categoria 
                   FROM Produtos p
                   INNER JOIN Categorias c ON p.CategoriaId = c.Id
                   WHERE p.Estoque < @Minimo
                   ORDER BY p.Estoque ASC";

    using (SqlConnection conn = DatabaseConnection.GetConnection())
    {
        conn.Open();

        using (SqlCommand cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.AddWithValue("@Minimo", quantidadeMinima); 

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine($"\n🚨 Produtos com estoque abaixo de {quantidadeMinima} unidades:\n");

                if (!reader.HasRows)
                {
                    Console.WriteLine(" Todos os produtos estão com estoque regular.");
                    return;
                }

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string nome = reader.GetString(1);
                    int estoque = reader.GetInt32(2);
                    string categoria = reader.GetString(3);

                    // Alerta visual
                    string alerta = estoque <= 5 ? "⚠️ ESTOQUE CRÍTICO!" : "🚨 Estoque baixo";

                    Console.WriteLine($"{id} | {nome} | Estoque: {estoque} | Categoria: {categoria} → {alerta}");
                }

                Console.WriteLine("\n ⚠️ Reabasteça os itens listados acima.\n");
            }
        }
    }
}

    // DESAFIO 2: Buscar produtos por nome (LIKE)
    public void BuscarProdutosPorNome(string termoBusca)
    {
        // TODO: Implemente busca com LIKE
        // Dica: Use '%' + termoBusca + '%'

        string sql = @"SELECT Id, Nome, Preco, Estoque 
                    FROM Produtos 
                    WHERE Nome LIKE @Termo 
                    ORDER BY Nome";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Termo", "%" + termoBusca + "%");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\n Resultados da busca por \"{termoBusca}\":\n");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Nenhum produto encontrado com esse nome.");
                        return;
                    }

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nome = reader.GetString(1);
                        decimal preco = reader.GetDecimal(2);
                        int estoque = reader.GetInt32(3);

                        Console.WriteLine($" {id} | {nome} | R$ {preco:F2} | Estoque: {estoque}");
                    }

                    Console.WriteLine("\n Fim!\n");
                }
            }
        }
    }
}
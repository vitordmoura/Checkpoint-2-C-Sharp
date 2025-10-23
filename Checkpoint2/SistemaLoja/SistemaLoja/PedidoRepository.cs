using Microsoft.Data.SqlClient;

namespace SistemaLoja.Lab12_ConexaoSQLServer;

public class PedidoRepository
{
    // EXERCÍCIO 7: Criar pedido com itens (transação)
    public void CriarPedido(Pedido pedido, List<PedidoItem> itens)
    {

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            //Inicie a transação
            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                //1. Inserir pedido e obter ID
                string sqlPedido = "INSERT INTO Pedidos (ClienteId, DataPedido, ValorTotal) " +
                                   "OUTPUT INSERTED.Id " +
                                   "VALUES (@ClienteId, @DataPedido, @ValorTotal)";

                int pedidoId = 0;
                using (SqlCommand cmd = new SqlCommand(sqlPedido, conn, transaction))
                {
                    //Complete os parâmetros e execute
                    cmd.Parameters.AddWithValue("@ClienteId", pedido.ClienteId);
                    cmd.Parameters.AddWithValue("@DataPedido", pedido.DataPedido);
                    cmd.Parameters.AddWithValue("@ValorTotal", pedido.ValorTotal);

                    pedidoId = (int)cmd.ExecuteScalar();
                }

                //2. Inserir itens do pedido
                string sqlItem = "INSERT INTO PedidoItens (PedidoId, ProdutoId, Quantidade, PrecoUnitario) " +
                                 "VALUES (@PedidoId, @ProdutoId, @Quantidade, @PrecoUnitario)";

                foreach (var item in itens)
                {
                    using (SqlCommand cmd = new SqlCommand(sqlItem, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PedidoId", pedidoId);
                        cmd.Parameters.AddWithValue("@ProdutoId", item.ProdutoId);
                        cmd.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                        cmd.Parameters.AddWithValue("@PrecoUnitario", item.PrecoUnitario);

                        cmd.ExecuteNonQuery();
                    }

                    //3. Atualizar estoque dos produtos
                    string sqlEstoque = "UPDATE Produtos SET Estoque = Estoque - @Quantidade WHERE Id = @ProdutoId";

                    using (SqlCommand cmd = new SqlCommand(sqlEstoque, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                        cmd.Parameters.AddWithValue("@ProdutoId", item.ProdutoId);

                        cmd.ExecuteNonQuery();
                    }
                }

                //Commit da transação
                transaction.Commit();
                Console.WriteLine($"Pedido #{pedidoId} criado com sucesso!");
            }
            catch (Exception ex)
            {
                //Rollback em caso de erro
                transaction.Rollback();
                Console.WriteLine($"Erro ao criar pedido: {ex.Message}");
                throw;
            }
        }
    }


    // EXERCÍCIO 8: Listar pedidos de um cliente
    public void ListarPedidosCliente(int clienteId)
    {

        string sql = "SELECT Id, DataPedido, ValorTotal FROM Pedidos WHERE ClienteId = @ClienteId ORDER BY DataPedido DESC";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ClienteId", clienteId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\nPedidos do Cliente #{clienteId}:\n");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Nenhum pedido encontrado para este cliente.");
                        return;
                    }

                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        DateTime data = reader.GetDateTime(1);
                        decimal total = reader.GetDecimal(2);

                        Console.WriteLine($"Pedido #{id} | {data:dd/MM/yyyy} | R$ {total:F2}");
                    }

                    Console.WriteLine("\n Fim da listagem de pedidos.\n");
                }
            }
        }

    }

    // EXERCÍCIO 9: Obter detalhes completos de um pedido
    public void ObterDetalhesPedido(int pedidoId)
    {

        string sql = @"SELECT 
                        pi.ProdutoId,
                        p.Nome AS NomeProduto,
                        pi.Quantidade,
                        pi.PrecoUnitario,
                        (pi.Quantidade * pi.PrecoUnitario) AS Subtotal
                   FROM PedidoItens pi
                   INNER JOIN Produtos p ON pi.ProdutoId = p.Id
                   WHERE pi.PedidoId = @PedidoId";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@PedidoId", pedidoId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\n Detalhes do Pedido #{pedidoId}:\n");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Este pedido não possui itens cadastrados.");
                        return;
                    }

                    decimal total = 0;

                    while (reader.Read())
                    {
                        int produtoId = reader.GetInt32(0);
                        string nomeProduto = reader.GetString(1);
                        int quantidade = reader.GetInt32(2);
                        decimal precoUnitario = reader.GetDecimal(3);
                        decimal subtotal = reader.GetDecimal(4);

                        total += subtotal;

                        Console.WriteLine($" Produto: {nomeProduto} (ID: {produtoId})");
                        Console.WriteLine($" Quantidade: {quantidade}");
                        Console.WriteLine($" Preço Unitário: R$ {precoUnitario:F2}");
                        Console.WriteLine($" Subtotal: R$ {subtotal:F2}\n");
                    }

                    Console.WriteLine($"Total do Pedido: R$ {total:F2}\n");
                }
            }
        }

    }

    // DESAFIO 3: Calcular total de vendas por período
    public void TotalVendasPorPeriodo(DateTime dataInicio, DateTime dataFim)
    {

        string sql = @"SELECT SUM(ValorTotal) 
                   FROM Pedidos 
                   WHERE DataPedido BETWEEN @Inicio AND @Fim";

        using (SqlConnection conn = DatabaseConnection.GetConnection())
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Inicio", dataInicio);
                cmd.Parameters.AddWithValue("@Fim", dataFim);

                object resultado = cmd.ExecuteScalar();

                decimal total = resultado != DBNull.Value ? Convert.ToDecimal(resultado) : 0;

                Console.WriteLine($"\n Total de vendas entre {dataInicio:dd/MM/yyyy} e {dataFim:dd/MM/yyyy}: R$ {total:F2}\n");
            }
        }

    }

}
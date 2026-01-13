using Microsoft.EntityFrameworkCore;
using BoutiqueElaph.Dados;

namespace BoutiqueElaph.Dados
{
    public class BoutiqueElaphContext : DbContext
    {
        public BoutiqueElaphContext(DbContextOptions<BoutiqueElaphContext> options)
            : base(options)
        {
        }

        // Tabelas
        public DbSet<Produto> Produtos { get; set; }

        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<Fornecedor> Fornecedores { get; set; }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Compra> Compras { get; set; }

        public DbSet<ItemCompra> ItensCompra { get; set; }

        public DbSet<Venda> Vendas { get; set; }

        public DbSet<ItemVenda> ItensVenda { get; set; }

        public DbSet<Pagamento> Pagamentos { get; set; }

         public DbSet<EstoqueMovimento> EstoqueMovimentos { get; set; }  

             public DbSet<Usuario> Usuarios { get; set; } 
               public DbSet<Funcionario> Funcionarios { get; set; } 


 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔗 Produto ↔ Fornecedor
            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Fornecedor)
                .WithMany(f => f.Produtos)
                .HasForeignKey(p => p.FornecedorID)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔗 Produto ↔ Categoria
            modelBuilder.Entity<Produto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Produtos)
                .HasForeignKey(p => p.CategoriaID)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔗 Compra ↔ Fornecedor
            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Fornecedor)
                .WithMany()
                .HasForeignKey(c => c.FornecedorID)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔗 ItemCompra ↔ Compra
            modelBuilder.Entity<ItemCompra>()
                .HasOne(ic => ic.Compra)
                .WithMany(c => c.Itens)
                .HasForeignKey(ic => ic.CompraID)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔗 ItemCompra ↔ Produto
            modelBuilder.Entity<ItemCompra>()
                .HasOne(ic => ic.Produto)
                .WithMany()
                .HasForeignKey(ic => ic.ProdutoID)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔗 Venda ↔ Cliente
            modelBuilder.Entity<Venda>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Vendas)
                .HasForeignKey(v => v.ClienteID)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔗 ItemVenda ↔ Venda
            modelBuilder.Entity<ItemVenda>()
                .HasOne(iv => iv.Venda)
                .WithMany(v => v.Itens)
                .HasForeignKey(iv => iv.VendaID)
                .OnDelete(DeleteBehavior.Cascade);

            // 🔗 ItemVenda ↔ Produto
            modelBuilder.Entity<ItemVenda>()
                .HasOne(iv => iv.Produto)
                .WithMany()
                .HasForeignKey(iv => iv.ProdutoID)
                .OnDelete(DeleteBehavior.Restrict);

             // Venda ↔ Pagamento
modelBuilder.Entity<Pagamento>()
    .HasOne(p => p.Venda)          // Cada Pagamento pertence a uma Venda
    .WithMany(v => v.Pagamentos)   // Uma Venda pode ter vários Pagamentos
    .HasForeignKey(p => p.VendaID) // A chave estrangeira no Pagamento
    .OnDelete(DeleteBehavior.Cascade); // Se a venda for deletada, os pagamentos também



 modelBuilder.Entity<Funcionario>()
        .HasOne(f => f.Usuario)
        .WithOne(u => u.Funcionario)
        .HasForeignKey<Usuario>(u => u.FuncionarioID);

        }
    }
}

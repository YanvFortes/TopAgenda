using BarbaAgenda.BLL.Entities.Interfaces;
using BarbaAgenda.BLL.Utils.Interfaces;
using BarbaAgenda.DAL.Entities.Interfaces;
using BarbaAgenda.DTO.Entities;
using BarbaAgenda.DTO.Enums;
using BarbaAgenda.DTO.Utils;
using Microsoft.EntityFrameworkCore;

namespace BarbaAgenda.BLL.Entities;

public class MovimentacaoEstoqueBLL : IMovimentacaoEstoqueBLL
{
    private readonly IMovimentacaoEstoqueDAL _movimentacaoDAL;
    private readonly IProdutoDAL _produtoDAL;
    private readonly IUsuarioContexto _usuarioContexto;

    public MovimentacaoEstoqueBLL(
        IMovimentacaoEstoqueDAL movimentacaoDAL,
        IProdutoDAL produtoDAL,
        IUsuarioContexto usuarioContexto)
    {
        _movimentacaoDAL = movimentacaoDAL;
        _produtoDAL = produtoDAL;
        _usuarioContexto = usuarioContexto;
    }

    public async Task<List<MovimentacaoEstoqueDTO>> ObterPorProdutoAsync(int produtoId)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        var query = _movimentacaoDAL
            .GetQuery()
            .Where(x =>
                x.EmpresaId == empresaId &&
                x.ProdutoId == produtoId)
            .OrderByDescending(x => x.DataMovimentacao)
            .Select(x => new MovimentacaoEstoqueDTO
            {
                Id = x.Id,
                ProdutoId = x.ProdutoId,
                Tipo = x.Tipo,
                Quantidade = x.Quantidade,
                Observacao = x.Observacao,
                DataMovimentacao = x.DataMovimentacao
            });

        return await query.ToListAsync();
    }

    public async Task<RetornoDTO<bool>> RegistrarMovimentacaoAsync(MovimentacaoEstoqueDTO dto)
    {
        var empresaId = _usuarioContexto.ObterEmpresaId();

        if (dto.Quantidade <= 0)
            return new(false, "Quantidade inválida.");

        var produto = await _produtoDAL.GetByIdAsync(dto.ProdutoId);

        if (produto == null || produto.EmpresaId != empresaId)
            return new(false, "Produto não encontrado.");

        if (dto.Tipo == TipoMovimentacao.Saida &&
            produto.QuantidadeEstoque < dto.Quantidade)
            return new(false, "Estoque insuficiente.");

        if (dto.Tipo == TipoMovimentacao.Entrada)
            produto.QuantidadeEstoque += dto.Quantidade;
        else
            produto.QuantidadeEstoque -= dto.Quantidade;

        await _produtoDAL.EditAsync(produto.Id, produto);

        dto.EmpresaId = empresaId.Value;
        dto.DataMovimentacao = DateTime.UtcNow;

        await _movimentacaoDAL.CreateAsync(dto);

        return new(true, "Movimentação registrada.");
    }
}
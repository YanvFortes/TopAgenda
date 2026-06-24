namespace BarbaAgenda.DTO.Enums;

public enum StatusAgendamento
{
    Pendente = 1,
    Confirmado = 2,
    Cancelado = 3,
    Finalizado = 4,
    NaoCompareceu = 5
}

public enum TipoMovimentacao
{
    Entrada = 0,
    Saida = 1,
    Ajuste = 2
}

public enum StatusAssinatura
{
    Trial,
    Ativa,
    Atrasada,
    Cancelada,
    Expirada
}

public enum StatusPagamento
{
    Pendente,
    Concluido,
    Cancelado,
}

public enum MetodoPagamento
{
    PIX,
    Cartao,
    Boleto
}
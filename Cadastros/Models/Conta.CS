namespace BancoAulaAPI.Cadastros.Models;

public enum TipoConta
{
    Corrente,
    Poupanca,
    Salario
}

public class Conta
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public int AgenciaId { get; set; }

    public int Numero { get; set; }

    public TipoConta Tipo { get; set; } = TipoConta.Corrente;

    public decimal Saldo { get; set; }

    public bool Ativa { get; set; } = true;
}
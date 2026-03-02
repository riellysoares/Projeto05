using System;
using ConsoleApp4;

class Program
{
    static void Main(string[] args)
    {

        PessoaFisica cliente1 = new PessoaFisica
        {
            Nome = "Elaine Cavalcante",
            Endereco = "Rua F, 32",
            Email = "elaine@email.com",
            CPF = "123.456.789-00"
        };

        PessoaJuridica cliente2 = new PessoaJuridica
        {
            Nome = "LanePaixaoStudio",
            Endereco = "Av. Raimundo, 1500",
            Email = "lanepaixaostudio@empresa.com",
            CNPJ = "12.345.678/0001-99",
            RazaoSocial = "LANEPAIXAOSTUDIO"
        };

        ContaCorrente conta1 = new ContaCorrente
        {
            NumeroConta = "0001",
            Titular = cliente1
        };

        ContaCorrente conta2 = new ContaCorrente
        {
            NumeroConta = "0002",
            Titular = cliente2
        };

        TransacaoPix pix = new TransacaoPix
        {
            Valor = 800,
            Origem = conta1,
            Destino = conta2,
            ChavePix = "email@pix.com"
        };

        Console.WriteLine("Validação PIX: " + pix.Validar());

        TransacaoTed ted = new TransacaoTed
        {
            Valor = 6000,
            Origem = conta1,
            Destino = conta2
        };

        Console.WriteLine("Validação TED: " + ted.Validar());

        Console.WriteLine("\nDocumento do Cliente 1:");
        cliente1.ExibirDocumento();

        Console.WriteLine("\nDocumento do Cliente 2:");
        cliente2.ExibirDocumento();




        decimal valor1 = 15_750_000_000m;
        ExibirRelatorio(valor1, new ConversorBilhoes());

        decimal valor2 = 1_250_000_000_000m;
        ExibirRelatorio(valor2, new ConversorTrilhoes());

        decimal totalTransacoes = 5_000 * 2_000_000m;
        ExibirRelatorio(totalTransacoes, new ConversorBilhoes());
    }


    
    public static void ExibirRelatorio(decimal valorBruto, IConversorGrandeza conversor)
    {
        decimal valorConvertido = conversor.Converter(valorBruto);
        Console.WriteLine($"Valor convertido: {valorConvertido:N2} {conversor.ObterSimbolo()}");
    }
}
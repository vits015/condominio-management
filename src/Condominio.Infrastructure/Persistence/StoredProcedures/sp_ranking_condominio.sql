CREATE OR ALTER PROCEDURE dbo.sp_ranking_condominio
    @dt_inicio SMALLDATETIME,
    @dt_termino SMALLDATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF @dt_inicio IS NULL OR @dt_termino IS NULL
    BEGIN
        THROW 50001, 'As datas de início e término são obrigatórias.', 1;
    END;

    IF @dt_inicio > @dt_termino
    BEGIN
        THROW 50002, 'A data inicial não pode ser superior à data final.', 1;
    END;

    ;WITH PagamentosPorApartamento AS
    (
        SELECT
            P.CODIGO_APARTAMENTO,
            SUM(P.VALOR_PAGAMENTO) AS VALOR_PAGAMENTO
        FROM dbo.TABELA_PAGAMENTOS_CONDOMINIO P
        WHERE P.DATA_PAGAMENTO >= CAST(@dt_inicio AS DATE)
          AND P.DATA_PAGAMENTO < DATEADD(DAY, 1, CAST(@dt_termino AS DATE))
        GROUP BY
            P.CODIGO_APARTAMENTO
    )
    SELECT TOP (3)
        A.CODIGO_APARTAMENTO,
        A.CODIGO_EDIFICIO,
        E.NOME_EDIFICIO,
        A.METRAGEM,
        A.ANDAR,
        A.NUMERO_QUARTOS,
        C.NOME_CIDADE,
        C.ESTADO,
        PC.VALOR_PAGAMENTO
    FROM PagamentosPorApartamento PC
    INNER JOIN dbo.TABELA_APARTAMENTO A
        ON A.CODIGO_APARTAMENTO = PC.CODIGO_APARTAMENTO
    INNER JOIN dbo.TABELA_EDIFICIO E
        ON E.CODIGO_EDIFICIO = A.CODIGO_EDIFICIO
    INNER JOIN dbo.TABELA_CIDADE C
        ON C.CODIGO_CIDADE = E.CODIGO_CIDADE
    ORDER BY
        PC.VALOR_PAGAMENTO DESC,
        A.CODIGO_APARTAMENTO ASC;
END;
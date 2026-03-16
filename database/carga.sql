DECLARE @Loja INT = 1
DECLARE @ModeloReceita TINYINT
DECLARE @Categoria VARCHAR(50)
DECLARE @Percentual DECIMAL(5,4)

WHILE @Loja <= 200
BEGIN

    DECLARE @SiglaLoja VARCHAR(10) = CONCAT('LJ', FORMAT(@Loja,'000'))

    DECLARE @Regra INT = 1

    WHILE @Regra <= 100
    BEGIN

        SET @ModeloReceita = ((@Regra - 1) % 5) + 1

        SET @Categoria =
        CASE ((@Regra - 1) % 5)
            WHEN 0 THEN 'SUV'
            WHEN 1 THEN 'HATCH'
            WHEN 2 THEN 'SEDAN'
            WHEN 3 THEN 'PICKUP'
            ELSE 'VAN'
        END

        SET @Percentual = ROUND(RAND(CHECKSUM(NEWID())) * 0.20,4)

        INSERT INTO RegrasDeflacao (
            SiglaLoja,
            ModeloReceita,
            CategoriaVeiculo,
            PercentualDeflacao,
            DataCriacao,
            DataInativacao
        )
        VALUES (
            @SiglaLoja,
            @ModeloReceita,
            @Categoria,
            @Percentual,
            DATEADD(DAY, -@Regra, GETDATE()),
            CASE 
                WHEN @Regra <= 90 
                THEN DATEADD(DAY, -@Regra + 1, GETDATE())
                ELSE NULL
            END
        )

        SET @Regra = @Regra + 1

    END

    SET @Loja = @Loja + 1

END
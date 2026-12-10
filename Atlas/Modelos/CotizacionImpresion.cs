namespace Atlas.Modelos;

public sealed record MaterialFilamento(string Codigo, string Nombre, decimal DensidadGcm3);

public static class MaterialesFilamento
{
    // Densidades de ficha: PLA, PETG, ABS y PP según Bitfab; TPU, ASA, Nylon y PC según VOXFIL.
    // PPU no aparece en esas fichas: 1,20 g/cm³ es la del poliuretano sólido.
    public static readonly IReadOnlyList<MaterialFilamento> Catalogo =
    [
        new("PLA", "PLA", 1.24m),
        new("PETG", "PETG", 1.27m),
        new("TPU", "TPU", 1.21m),
        new("PPU", "PPU", 1.20m),
        new("ABS", "ABS", 1.04m),
        new("ASA", "ASA", 1.07m),
        new("NYLON", "Nylon", 1.14m),
        new("PC", "PC", 1.20m),
        new("PP", "PP", 0.90m)
    ];

    public static MaterialFilamento Buscar(string? codigo)
    {
        foreach (var material in Catalogo)
        {
            if (string.Equals(material.Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                return material;
        }

        return Catalogo[0];
    }
}

public sealed record DesgloseCotizacion(
    decimal SolidoCm3,
    decimal FilamentoCm3,
    decimal Gramos,
    decimal CostoFilamento,
    decimal Horas,
    decimal CostoEnergia,
    decimal CostoMaquina,
    decimal Costo,
    decimal PrecioSugerido,
    bool SolidoConfiable);

public static class CotizacionImpresion
{
    public const decimal Relleno = 0.20m;
    public const decimal EspesorParedMm = 1.2m;
    public const decimal PrecioKg = 85000m;
    public const decimal HorasDefecto = 1m;
    public const decimal Vatios = 120m;
    public const decimal TarifaKwh = 900m;
    public const decimal CostoHora = 5000m;
    public const decimal Margen = 0.40m;

    public static DesgloseCotizacion Calcular(double volumenMm3, double areaMm2) =>
        Calcular(
            (decimal)volumenMm3,
            (decimal)areaMm2,
            Relleno,
            EspesorParedMm,
            "PLA",
            PrecioKg,
            HorasDefecto,
            Vatios,
            TarifaKwh,
            CostoHora,
            Margen);

    // shortcut: paredes = área × espesor y el resto va al relleno; el tiempo lo escribe quien cotiza, no sale de un laminador.
    public static DesgloseCotizacion Calcular(
        decimal volumenMm3,
        decimal areaMm2,
        decimal relleno,
        decimal espesorParedMm,
        string? material,
        decimal precioKg,
        decimal horas,
        decimal vatios,
        decimal tarifaKwh,
        decimal costoHora,
        decimal margen)
    {
        if (volumenMm3 < 0) volumenMm3 = 0;
        if (areaMm2 < 0) areaMm2 = 0;
        if (relleno < 0) relleno = 0;
        if (relleno > 1) relleno = 1;
        if (espesorParedMm < 0) espesorParedMm = 0;
        if (precioKg < 0) precioKg = 0;
        if (horas < 0) horas = 0;
        if (vatios < 0) vatios = 0;
        if (tarifaKwh < 0) tarifaKwh = 0;
        if (costoHora < 0) costoHora = 0;
        if (margen < 0) margen = 0;

        decimal densidadGcm3 = MaterialesFilamento.Buscar(material).DensidadGcm3;
        bool solidoConfiable = volumenMm3 >= 1m;
        decimal cascara = areaMm2 * espesorParedMm;
        decimal filamentoMm3 = solidoConfiable
            ? Math.Min(volumenMm3, cascara) + Math.Max(0, volumenMm3 - cascara) * relleno
            : cascara;

        decimal filamentoCm3 = filamentoMm3 / 1000m;
        decimal gramos = filamentoCm3 * densidadGcm3;
        decimal costoFilamento = gramos / 1000m * precioKg;
        decimal costoEnergia = horas * (vatios / 1000m) * tarifaKwh;
        decimal costoMaquina = horas * costoHora;
        decimal costo = costoFilamento + costoEnergia + costoMaquina;

        return new DesgloseCotizacion(
            Redondear(volumenMm3 / 1000m),
            Redondear(filamentoCm3),
            Redondear(gramos),
            Redondear(costoFilamento),
            Math.Round(horas, 4, MidpointRounding.AwayFromZero),
            Redondear(costoEnergia),
            Redondear(costoMaquina),
            Redondear(costo),
            Redondear(costo * (1 + margen)),
            solidoConfiable);
    }

    private static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}

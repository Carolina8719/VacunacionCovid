using System;
using System.Collections.Generic;
using System.Linq;

namespace VacunacionCovid
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ============================================================
            // GENERACIÓN DE DATOS FICTICIOS
            // ============================================================

            // Conjunto universo: 500 ciudadanos
            HashSet<string> ciudadanos = new HashSet<string>();
            for (int i = 1; i <= 500; i++)
                ciudadanos.Add($"Ciudadano {i}");

            // Conjunto de vacunados con Pfizer (ciudadanos 1–75)
            HashSet<string> vacunadosPfizer = new HashSet<string>();
            for (int i = 1; i <= 75; i++)
                vacunadosPfizer.Add($"Ciudadano {i}");

            // Conjunto de vacunados con AstraZeneca (ciudadanos 51–125)
            // Se solapan intencionalmente con Pfizer (ciudadanos 51–75)
            // para simular ciudadanos con ambas dosis
            HashSet<string> vacunadosAstraZeneca = new HashSet<string>();
            for (int i = 51; i <= 125; i++)
                vacunadosAstraZeneca.Add($"Ciudadano {i}");

            // ============================================================
            // OPERACIONES DE TEORÍA DE CONJUNTOS
            // ============================================================

            // 1. Ciudadanos NO vacunados
            //    Complemento: U - (Pfizer ∪ AstraZeneca)
            HashSet<string> unionVacunados = new HashSet<string>(vacunadosPfizer);
            unionVacunados.UnionWith(vacunadosAstraZeneca);

            HashSet<string> noVacunados = new HashSet<string>(ciudadanos);
            noVacunados.ExceptWith(unionVacunados);

            // 2. Ciudadanos con AMBAS dosis
            //    Intersección: Pfizer ∩ AstraZeneca
            HashSet<string> ambasDosis = new HashSet<string>(vacunadosPfizer);
            ambasDosis.IntersectWith(vacunadosAstraZeneca);

            // 3. Solo Pfizer (Pfizer - AstraZeneca)
            HashSet<string> soloPfizer = new HashSet<string>(vacunadosPfizer);
            soloPfizer.ExceptWith(vacunadosAstraZeneca);

            // 4. Solo AstraZeneca (AstraZeneca - Pfizer)
            HashSet<string> soloAstraZeneca = new HashSet<string>(vacunadosAstraZeneca);
            soloAstraZeneca.ExceptWith(vacunadosPfizer);

            // ============================================================
            // PRESENTACIÓN DE RESULTADOS
            // ============================================================

            Separador('=', 60);
            Console.WriteLine("   MINISTERIO DE SALUD - CAMPAÑA VACUNACIÓN COVID-19");
            Separador('=', 60);

            Console.WriteLine($"\n📊 RESUMEN GENERAL");
            Separador('-', 60);
            Console.WriteLine($"  Universo total de ciudadanos   : {ciudadanos.Count}");
            Console.WriteLine($"  Vacunados con Pfizer           : {vacunadosPfizer.Count}");
            Console.WriteLine($"  Vacunados con AstraZeneca      : {vacunadosAstraZeneca.Count}");
            Console.WriteLine($"  Total vacunados (Pfizer ∪ AZ)  : {unionVacunados.Count}");

            // ---- Listado 1 ----
            ImprimirListado(
                "1. CIUDADANOS NO VACUNADOS  [ U - (Pfizer ∪ AstraZeneca) ]",
                noVacunados);

            // ---- Listado 2 ----
            ImprimirListado(
                "2. CIUDADANOS CON AMBAS DOSIS  [ Pfizer ∩ AstraZeneca ]",
                ambasDosis);

            // ---- Listado 3 ----
            ImprimirListado(
                "3. CIUDADANOS SOLO PFIZER  [ Pfizer - AstraZeneca ]",
                soloPfizer);

            // ---- Listado 4 ----
            ImprimirListado(
                "4. CIUDADANOS SOLO ASTRAZENECA  [ AstraZeneca - Pfizer ]",
                soloAstraZeneca);

            Separador('=', 60);
            Console.WriteLine("  Fin del reporte.");
            Separador('=', 60);
        }

        // ----------------------------------------------------------------
        // Imprime un listado numerado con su título y total
        // ----------------------------------------------------------------
        static void ImprimirListado(string titulo, HashSet<string> conjunto)
        {
            Console.WriteLine($"\n{titulo}");
            Separador('-', 60);
            Console.WriteLine($"  Total: {conjunto.Count} ciudadanos\n");

            var lista = conjunto.OrderBy(c =>
            {
                // Ordenar numéricamente por el número del ciudadano
                var partes = c.Split(' ');
                return int.Parse(partes[^1]);
            }).ToList();

            // Mostrar en columnas de 4
            int cols = 4;
            for (int i = 0; i < lista.Count; i++)
            {
                Console.Write($"  {lista[i],-18}");
                if ((i + 1) % cols == 0 || i == lista.Count - 1)
                    Console.WriteLine();
            }
        }

        static void Separador(char c, int largo) =>
            Console.WriteLine(new string(c, largo));
    }
}
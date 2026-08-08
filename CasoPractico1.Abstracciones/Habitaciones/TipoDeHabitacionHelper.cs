namespace CasoPractico1.Abstracciones.Habitaciones
{
    public static class TipoDeHabitacionHelper
    {
        public const int Junior = 1;
        public const int Superior = 2;
        public const int Suite = 3;

        public static string ObtenerNombre(int tipoDeHabitacion)
        {
            switch (tipoDeHabitacion)
            {
                case Junior:
                    return "Junior";
                case Superior:
                    return "Superior";
                case Suite:
                    return "Suite";
                default:
                    return "Desconocido";
            }
        }
    }
}

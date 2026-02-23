namespace Promedioycalificacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Calificaciones y Promedios");
            Console.WriteLine();

            double n1, n2, n3, n4, promedio, nt;
            string nombre, estatus;
            string Cuadro = " ";


            Console.WriteLine("Ingrese numero de estudiantes");
            nt = Convert.ToDouble(Console.ReadLine());

            for (int i = 1; i <= nt; i++)
            {
                Console.WriteLine("Ingrese nombre del estudiante");
                nombre = Console.ReadLine();

                Console.WriteLine("Primera calificaion: ");
                n1 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Segunda calificaion: ");
                n2 = Convert.ToDouble(Console.ReadLine());


                Console.WriteLine("Tercera calificaion: ");
                n3 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Cuarta calificaion: ");
                n4 = Convert.ToDouble(Console.ReadLine());

                promedio = (n1 + n2 + n3 + n4) / 4;

                if (promedio >= 70)
                {
                    estatus = "Aprobado";

                }
                else
                {
                    estatus = "Desaprobado";
                }



                Cuadro += string.Format("{0,-20} {1,-8} {2,-8} {3,-8} {4,-8} {5,-10} {6,-10}\n",
                                nombre, n1, n2, n3, n4, promedio, estatus);
            }

            Console.Clear();
            string Cuerpo = string.Format("{0,-20} {1,-8} {2,-8} {3,-8} {4,-8} {5,-10} {6,-10}",
                                           "Estudiante", "Nota 1", "Nota 2", "Nota 3", "Nota 4", "Promedio", "Estatus");

            Console.WriteLine(Cuerpo);
            Console.WriteLine(new string('-', Cuerpo.Length));
            Console.Write(Cuadro);
        }
            
            
        }

      

        }
    




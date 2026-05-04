Public class Empleado : Persona
{
    private double sueldo;
    public string cargo;
    public double sueldo;
    {
        get { return sueldo;}
        set
        {
            if (value >= 1000000 && value <= 2000000 )
            {
                sueldo = value;
            } else
            {
                Console.WriteLine("Error.. El sueldo debe estar entre 1000000 - 2000000 ");
            }

        }
        public Empleado
        (
             string nombre,
             string documento,
             string correo,
             int edad,
             double sueldo,
             string  cargo,
        )
        :base (nombre, documento, correo, edad);
        {
            this.sueldo = sueldo;
            this.cargo = cargo;
        }
    }
    
}

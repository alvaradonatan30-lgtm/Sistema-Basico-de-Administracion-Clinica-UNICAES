class Program
{
    const int MAX_REGISTROS = 100;

    static string[] expedientesPacientes = new string[MAX_REGISTROS];
    static string[] nombresPacientes = new string[MAX_REGISTROS];
    static int[] edadesPacientes = new int[MAX_REGISTROS];
    static string[] sexosPacientes = new string[MAX_REGISTROS];
    static string[] sangrePacientes = new string[MAX_REGISTROS];
    static string[] telefonosPacientes = new string[MAX_REGISTROS];
    static int contadorPacientes = 0;

    static string[] codigosMedicos = new string[MAX_REGISTROS];
    static string[] nombresMedicos = new string[MAX_REGISTROS];
    static string[] especialidadesMedicos = new string[MAX_REGISTROS];
    static int[] aniosExpMedicos = new int[MAX_REGISTROS];
    static string[] medicoHorarios = new string[MAX_REGISTROS];
    static int contadorMedicos = 0;

    static int numeroConsultorio = 0;
    static int pisoConsultorio = 0;
    static int capacidadSalaEspera = 0;
    static int pacientesEnEspera = 0;
    static string consultorioDisponible = "NO";
    static bool consultorioRegistrado = false;

    static int numeroCita = 0;
    static string nombrePacienteCita = "";
    static string nombreMedicoCita = "";
    static string fechaCita = "";
    static string horaCita = "";
    static string tipoConsultaCita = "";
    static bool citaRegistrada = false;

    static string nombreEspecialidad = "";
    static int medicosAsignados = 0;
    static int consultoriosDisponiblesEsp = 0;
    static string responsableArea = "";
    static bool especialidadRegistrada = false;

    static void PacienteMenu()
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("       ADMINISTRADOR DE PACIENTES           ");
            Console.WriteLine("============================================");
            
            Console.WriteLine("\n1. Registrar Paciente");
            Console.WriteLine("2. Consultar Pacientes");
            Console.WriteLine("3. Mostrar Informacion registrada");
            Console.WriteLine("4. Regresar al menu principal");
            Console.Write("Ingrese una opcion: ");

            if(!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarPaciente();
                    break;
                case 2:
                    ConsultarPacientes();
                    break;
                case 3:
                    MostrarPacientes();
                    break;
                case 4:
                    Console.WriteLine("Regresando al menu principal...");
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 4);
    }

    static void RegistrarPaciente()
    {
        if (contadorPacientes < MAX_REGISTROS)
        {
            string sexo;
            int edadTemporal = 0;

            bool expedienteValido = false;
            do
            {
                Console.Write("Ingrese el numero de expediente del paciente: ");
                expedientesPacientes[contadorPacientes] = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(expedientesPacientes[contadorPacientes]))
                {
                    expedienteValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El expediente no puede estar vacio. Intente nuevamente.");
                }
            } while (!expedienteValido);

            bool nombreValido = false;
            do
            {
                Console.Write("Ingrese el nombre del paciente: ");
                nombresPacientes[contadorPacientes] = Console.ReadLine().Trim();
                if (!string.IsNullOrWhiteSpace(nombresPacientes[contadorPacientes]))
                {
                    nombreValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El nombre no puede estar vacio. Intente nuevamente.");
                }
            } while (!nombreValido);

            bool edadValida = false;
            do
            {
                Console.WriteLine("Ingrese la edad del paciente: ");
                if (int.TryParse(Console.ReadLine(), out edadTemporal) && edadTemporal >= 0)
                {
                    edadValida = true;
                }
                else
                {
                    Console.WriteLine("Error: La edad debe ser positiva. Intente nuevamente.");
                }
            } while (!edadValida);
            edadesPacientes[contadorPacientes] = edadTemporal;

            bool sexoValido = false;
            do
            {
                Console.WriteLine("Ingrese el sexo del paciente (M = Masculino/F = Femenino): ");
                sexosPacientes[contadorPacientes] = Console.ReadLine().Trim().ToUpper();

                if (sexosPacientes[contadorPacientes] == "M" || sexosPacientes[contadorPacientes] == "F")
                {
                    sexoValido = true;
                }
                else
                {
                    Console.WriteLine("Error: Sexo invalido. Intente nuevamente escribiendo M o F.");
                }
            }while(!sexoValido);

            bool sangreValida = false;
            do
            {
                Console.WriteLine("Ingrese el tipo de sangre del paciente: ");
                sangrePacientes[contadorPacientes] = Console.ReadLine().Trim().ToUpper();
                if (!string.IsNullOrWhiteSpace(sangrePacientes[contadorPacientes]))
                {
                    sangreValida = true;
                }
                else
                {
                    Console.WriteLine("Error: El tipo de sangre no puede estar vacio. Intente nuevamente.");
                }
            } while (!sangreValida);

            bool telefonoValido = false;
            do
            {
                Console.WriteLine("Ingrese el telefono del paciente: ");
                telefonosPacientes[contadorPacientes] = Console.ReadLine();
                if(!string.IsNullOrWhiteSpace(telefonosPacientes[contadorPacientes]))
                {
                    telefonoValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El telefono no puede estar vacio. Intente nuevamente.");
                }
            }while (!telefonoValido);

            contadorPacientes++;
            Console.WriteLine("Paciente registrado exitosamente.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Se ha alcanzado el limite de registros de pacientes.");
        }
    }

    static void ConsultarPacientes()
    {
        if (contadorPacientes == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        Console.Clear();
        Console.WriteLine("Ingrese el numero de expediente del paciente: ");
        string expedienteBuscado = Console.ReadLine().Trim().ToUpper();
        bool encontrado = false;

        for (int i = 0; i < contadorPacientes; i++)
        {
            if (expedientesPacientes[i].ToUpper() == expedienteBuscado)
            {
                Console.WriteLine("============================================");
                Console.WriteLine($"Expediente: {expedientesPacientes[i]}");
                Console.WriteLine($"Nombre completo: {nombresPacientes[i]}");
                Console.WriteLine($"Edad: {edadesPacientes[i]}");
                Console.WriteLine($"Sexo: {sexosPacientes[i]}");
                Console.WriteLine($"Tipo de sangre: {sangrePacientes[i]}");
                Console.WriteLine($"Telefono: {telefonosPacientes[i]}");
                Console.WriteLine("============================================");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine($"\nEl paciente {expedienteBuscado} no se encuentra registrado en el sistema");
        }
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadLine();
    }

        static void MostrarPacientes()
        {
            if (contadorPacientes > 0)
            {
                Console.WriteLine("============================================");
                Console.WriteLine("         INFORMACION DE PACIENTES           ");
                Console.WriteLine("============================================");
                for (int i = 0; i < contadorPacientes; i++)
                {
                    Console.WriteLine($"Expediente: {expedientesPacientes[i]}");
                    Console.WriteLine($"Nombre: {nombresPacientes[i]}");
                    Console.WriteLine($"Edad: {edadesPacientes[i]}");
                    Console.WriteLine($"Sexo: {sexosPacientes[i]}");
                    Console.WriteLine($"Tipo de Sangre: {sangrePacientes[i]}");
                    Console.WriteLine($"Telefono: {telefonosPacientes[i]}");
                    Console.WriteLine("--------------------------------------------");
                }
            }
            else
            {
                Console.WriteLine("No hay pacientes registrados.");
            }
            
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadLine();
    }

        static void MedicoMenu()
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         ADMINISTRADOR DE MEDICOS           ");
            Console.WriteLine("============================================");

            Console.WriteLine("\n1. Registrar Medico");
            Console.WriteLine("2. Consultar Medicos");
            Console.WriteLine("3. Mostrar Informacion registrada");
            Console.WriteLine("4. Regresar al menu principal");
            Console.Write("Ingrese una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarMedico();
                    break;
                case 2:
                    ConsultarMedicos();
                    break;
                case 3:
                    MostrarMedicos();
                    break;
                case 4:
                    Console.WriteLine("Regresando al menu principal...");
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 4);
    }

    static void RegistrarMedico()
    {
        if (contadorMedicos < MAX_REGISTROS)
        {
            bool codigoValido = false;
            do
            {
                Console.WriteLine("Ingrese el codigo del medico: ");
                codigosMedicos[contadorMedicos] = Console.ReadLine().Trim().ToUpper();
                if(!string.IsNullOrWhiteSpace(codigosMedicos[contadorMedicos]))
                {
                    codigoValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El codigo no puede estar vacio. Intente nuevamente.");
                }
            }while (!codigoValido);

            bool nombreValido = false;
            do
            {
                Console.WriteLine("Ingrese el nombre del medico: ");
                nombresMedicos[contadorMedicos] = Console.ReadLine();

                if(!string.IsNullOrWhiteSpace(nombresMedicos[contadorMedicos]))
                {
                    nombreValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El nombre no puede estar vacio. Intente nuevamente.");
                }
            }while(!nombreValido);

            bool especialidadValida = false;
            do
            {
                Console.WriteLine("Ingrese la especialidad del medico: ");
                especialidadesMedicos[contadorMedicos] = Console.ReadLine();

                if(!string.IsNullOrWhiteSpace(especialidadesMedicos[contadorMedicos]))
                {
                    especialidadValida = true;
                }
                else
                {
                    Console.WriteLine("Error: La especialidad no puede estar vacia. Intente nuevamente.");
                }
            } while (!especialidadValida);

            bool aniosExpValido = false;
            int aniosExpTemporal = 0;
            do
            {
                Console.WriteLine("Ingrese los años de experiencia del medico: ");
                if (int.TryParse(Console.ReadLine(), out aniosExpTemporal) && aniosExpTemporal >= 0)
                {
                    aniosExpValido = true;
                }
                else
                {
                    Console.WriteLine("Error: Los años de experiencia deben ser positivos. Intente nuevamente.");
                }
            } while (!aniosExpValido);
            aniosExpMedicos[contadorMedicos] = aniosExpTemporal;

            bool horarioValido = false;
            do
            {
                Console.WriteLine("Ingrese el horario del medico: ");
                medicoHorarios[contadorMedicos] = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(medicoHorarios[contadorMedicos]))
                {
                    horarioValido = true;
                }
                else
                {
                    Console.WriteLine("Error: El horario no puede estar vacio. Intente nuevamente.");
                }
            } while(!horarioValido);
            
            contadorMedicos++;
            Console.WriteLine("Medico registrado exitosamente.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Se ha alcanzado el limite de registros de medicos.");
        }
    }

    static void ConsultarMedicos()
    {
        if(contadorMedicos == 0)
        {
            Console.WriteLine("No hay medicos registrados.");
            return;
        }

        Console.Clear();
        Console.WriteLine("Ingrese el codigo del medico: ");
        string codigoBuscado = Console.ReadLine().Trim().ToUpper();
        bool encontrado = false;

        for(int i = 0; i < contadorMedicos; i++)
        {
            if (codigosMedicos[i].ToUpper() == codigoBuscado)
            {
                Console.WriteLine("============================================");
                Console.WriteLine($"Codigo: {codigosMedicos[i]}");
                Console.WriteLine($"Nombre completo: {nombresMedicos[i]}");
                Console.WriteLine($"Especialidad: {especialidadesMedicos[i]}");
                Console.WriteLine($"Años de Experiencia: {aniosExpMedicos[i]}");
                Console.WriteLine($"Horario de atencion: {medicoHorarios[i]}");
                Console.WriteLine("============================================");
                encontrado = true;
                break;
            }
        }

        if(!encontrado)
        {
            Console.WriteLine($"\nEl medico {codigoBuscado} no se encuentra registrado en el sistema");
        }
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadLine();
    }

    static void MostrarMedicos()
    {
        if (contadorMedicos > 0)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         INFORMACION DE MEDICOS             ");
            Console.WriteLine("============================================");
            for (int i = 0; i < contadorMedicos; i++)
            {
                Console.WriteLine($"Codigo: {codigosMedicos[i]}");
                Console.WriteLine($"Nombre: {nombresMedicos[i]}");
                Console.WriteLine($"Especialidad: {especialidadesMedicos[i]}");
                Console.WriteLine($"Años de Experiencia: {aniosExpMedicos[i]}");
                Console.WriteLine($"Horario de atencion: {medicoHorarios[i]}");
                Console.WriteLine("--------------------------------------------");
            }
        }
        else
        {
            Console.WriteLine("No hay medicos registrados.");
        }
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void ConsultorioMenu()
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         ADMINISTRADOR DE CONSULTORIOS      ");
            Console.WriteLine("============================================");
            Console.WriteLine("\n1. Registrar Consultorio");
            Console.WriteLine("2. Mostrar Estado del Consultorio");
            Console.WriteLine("3. Regresar al menu principal");
            Console.Write("Ingrese una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarConsultorio();
                    break;
                case 2:
                    MostrarConsultorios();
                    break;
                case 3:
                    Console.WriteLine("Regresando al menu principal...");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 3);
    }

    static void RegistrarConsultorio()
    {
        Console.Clear();
        bool numeroValido = false;
        do
        {
            Console.WriteLine("Ingrese el numero del consultorio: ");
            if (int.TryParse(Console.ReadLine(), out numeroConsultorio) && numeroConsultorio > 0)
            {
                numeroValido = true;
            }
            else
            {
                Console.WriteLine("Error: ingrese un numero valido de consultorio (mayor a 0)");
            }
        } while (!numeroValido);

        bool pisoValido = false;
        do
        {
            Console.WriteLine("Ingrese el piso del consultorio: ");
            if ((int.TryParse(Console.ReadLine(), out pisoConsultorio) && pisoConsultorio > 0))
            {
                pisoValido = true;
            }
            else
            {
                Console.WriteLine("Error: ingrese un numero valido de piso (mayor a 0)");
            }
        } while (!pisoValido);

        bool capacidadValida = false;
        do
        {
            Console.WriteLine("Ingrese la cantidad maxima de la sala de espera: ");
            if (int.TryParse(Console.ReadLine(), out capacidadSalaEspera) && capacidadSalaEspera > 0)
            {
                capacidadValida = true;
            }
            else
            {
                Console.WriteLine("Error: ingrese un numero valido de capacidad (mayor a 0)");
            }
        } while (!capacidadValida);

        bool esperaValida = false;
        do
        {
            Console.WriteLine("Ingrese la cantidad de pacientes actualmente esperando: ");
            if (int.TryParse(Console.ReadLine(), out pacientesEnEspera) && pacientesEnEspera >= 0)
            {
                esperaValida = true;
            }
            else
            {
                Console.WriteLine("Error: ingrese una cantidad valida (0 o mayor)");
            }
        } while (!esperaValida);

        bool disponibleValido = false;
        do
        {
            Console.WriteLine("¿Está disponible el consultorio? (S = SI / N = NO): ");
            string respuesta = Console.ReadLine().Trim().ToUpper();

            if (respuesta == "S")
            {
                consultorioDisponible = "SI";
                disponibleValido = true;
            }
            else if (respuesta == "N")
            {
                consultorioDisponible = "NO";
                disponibleValido = true;
            }
            else
            {
                Console.WriteLine("Error: Ingrese S para SI o N para NO");
            }
        } while (!disponibleValido);

        consultorioRegistrado = true;
        Console.WriteLine("Consultorio registrado exitosamente.");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void MostrarConsultorios()
    {
        Console.Clear();
        if (!consultorioRegistrado)
        {
            Console.WriteLine("No hay consultorios registrados por el momento.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            return;
        }

        int espacioDisponible = capacidadSalaEspera - pacientesEnEspera;
        Console.WriteLine("============================================");
        Console.WriteLine("         INFORMACION DE CONSULTORIOS        ");
        Console.WriteLine("============================================");
        Console.WriteLine($"Numero de consultorio: {numeroConsultorio}");
        Console.WriteLine($"Piso del consultorio: {pisoConsultorio}");
        Console.WriteLine($"Capacidad de la sala de espera: {capacidadSalaEspera}");
        Console.WriteLine($"Pacientes en espera: {pacientesEnEspera}");
        Console.WriteLine($"Consultorio disponible: {consultorioDisponible}");

        if (espacioDisponible >= 0)
        {
            Console.WriteLine($"Espacio disponible en la sala de espera: {espacioDisponible}");
        }
        else
        {
            Console.WriteLine("Espacio disponible en la sala de espera: 0");
            int exceso = Math.Abs(espacioDisponible);
            Console.WriteLine($"¡ADVERTENCIA! Se ha superado la capacidad maxima por {exceso} paciente(s).");
            Console.ResetColor();
        }
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void CitaMenu()
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         ADMINISTRADOR DE CITAS             ");
            Console.WriteLine("============================================");
            Console.WriteLine("\n1. Registrar Cita");
            Console.WriteLine("2. Mostrar Citas");
            Console.WriteLine("3. Regresar al menu principal");
            Console.Write("Ingrese una opcion: ");
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }
            switch (opcion)
            {
                case 1:
                    RegistrarCita();
                    break;
                case 2:
                    MostrarCita();
                    break;
                case 3:
                    Console.WriteLine("Regresando al menu principal...");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 3);
    }

    static void RegistrarCita()
    {
        bool numValido = false;
        do
        {
            Console.Write("Ingrese el numero de cita: ");
            if (int.TryParse(Console.ReadLine(), out numeroCita) && numeroCita > 0)
            {
                numValido = true;
            }
            else
            {
                Console.WriteLine("Error: El numero de cita debe ser un numero entero positivo.");
            }
        } while (!numValido);

        bool pacienteValido = false;
        do
        {
            Console.Write("Ingrese el nombre completo del paciente: ");
            nombrePacienteCita = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(nombrePacienteCita))
            {
                pacienteValido = true;
            }
            else
            {
                Console.WriteLine("Error: El nombre del paciente no puede quedar vacio.");
            }
        } while (!pacienteValido);

        bool medicoValido = false;
        do
        {
            Console.Write("Ingrese el nombre completo del medico: ");
            nombreMedicoCita = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(nombreMedicoCita))
            {
                medicoValido = true;
            }
            else
            {
                Console.WriteLine("Error: El nombre del medico no puede quedar vacio.");
            }
        } while (!medicoValido);

        bool fechaValida = false;
        do
        {
            Console.Write("Ingrese la fecha de la cita (DD/MM/AAAA): ");
            fechaCita = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(fechaCita))
            {
                fechaValida = true;
            }
            else
            {
                Console.WriteLine("Error: La fecha no puede quedar vacia.");
            }
        } while (!fechaValida);

        bool horaValida = false;
        do
        {
            Console.Write("Ingrese la hora de la cita (HH:MM): ");
            horaCita = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(horaCita))
            {
                horaValida = true;
            }
            else
            {
                Console.WriteLine("Error: La hora no puede quedar vacia.");
            }
        } while (!horaValida);

        bool tipoValido = false;
        do
        {
            Console.Write("Ingrese el tipo de consulta (G = General / E = Especializada): ");
            string rpta = Console.ReadLine().Trim().ToUpper();
            if (rpta == "G")
            {
                tipoConsultaCita = "General";
                tipoValido = true;
            }
            else if (rpta == "E")
            {
                tipoConsultaCita = "Especializada";
                tipoValido = true;
            }
            else
            {
                Console.WriteLine("Error: Ingrese 'G' para consulta general o 'E' para especializada.");
            }
        } while (!tipoValido);

        citaRegistrada = true;

        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("      ¡CITA REGISTRADA CORRECTAMENTE!       ");
        Console.WriteLine("============================================");
        ImprimirDetallesCita();
        Console.WriteLine("============================================");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void MostrarCita()
    {
        if (!citaRegistrada)
        {
            Console.WriteLine("No hay citas registradas por el momento.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            return;
        }
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("         INFORMACION DE LA CITA             ");
        Console.WriteLine("============================================");
        ImprimirDetallesCita();
        Console.WriteLine("============================================");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void ImprimirDetallesCita()
    {
        Console.WriteLine($"Numero de cita: {numeroCita}");
        Console.WriteLine($"Nombre del paciente: {nombrePacienteCita}");
        Console.WriteLine($"Nombre del medico: {nombreMedicoCita}");
        Console.WriteLine($"Fecha de la cita: {fechaCita}");
        Console.WriteLine($"Hora de la cita: {horaCita}");
        Console.WriteLine($"Tipo de consulta: {tipoConsultaCita}");
    }

    static void EspecialidadMenu()
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("         ADMINISTRADOR DE ESPECIALIDADES    ");
            Console.WriteLine("============================================");
            Console.WriteLine("\n1. Registrar Especialidad");
            Console.WriteLine("2. Mostrar Especialidades");
            Console.WriteLine("3. Regresar al menu principal");
            Console.Write("Ingrese una opcion: ");
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }
            switch (opcion)
            {
                case 1:
                    RegistrarEspecialidad();
                    break;
                case 2:
                    MostrarEspecialidad();
                    break;
                case 3:
                    Console.WriteLine("Regresando al menu principal...");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadLine();
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 3);
    }

    static void RegistrarEspecialidad()
    {
        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("           REGISTRAR ESPECIALIDAD           ");
        Console.WriteLine("============================================");

        bool nombreValido = false;
        do
        {
            Console.Write("Ingrese el nombre de la especialidad: ");
            nombreEspecialidad = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(nombreEspecialidad))
            {
                nombreValido = true;
            }
            else
            {
                Console.WriteLine("Error: El nombre de la especialidad no puede quedar vacio.");
            }
        } while (!nombreValido);

        bool medicosValido = false;
        do
        {
            Console.Write("Ingrese la cantidad de medicos asignados: ");
            if (int.TryParse(Console.ReadLine(), out medicosAsignados) && medicosAsignados >= 0)
            {
                medicosValido = true;
            }
            else
            {
                Console.WriteLine("Error: Ingrese una cantidad valida de medicos (0 o mayor).");
            }
        } while (!medicosValido);

        bool consultoriosValido = false;
        do
        {
            Console.Write("Ingrese la cantidad de consultorios disponibles: ");
            if (int.TryParse(Console.ReadLine(), out consultoriosDisponiblesEsp) && consultoriosDisponiblesEsp >= 0)
            {
                consultoriosValido = true;
            }
            else
            {
                Console.WriteLine("Error: Ingrese una cantidad valida de consultorios (0 o mayor).");
            }
        } while (!consultoriosValido);

        bool responsableValido = false;
        do
        {
            Console.Write("Ingrese el nombre del responsable del area: ");
            responsableArea = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(responsableArea))
            {
                responsableValido = true;
            }
            else
            {
                Console.WriteLine("Error: El nombre del responsable no puede quedar vacio.");
            }
        } while (!responsableValido);

        especialidadRegistrada = true;

        Console.Clear();
        Console.WriteLine("============================================");
        Console.WriteLine("    ¡ESPECIALIDAD REGISTRADA CON EXITO!     ");
        Console.WriteLine("============================================");
        ImprimirDetallesEspecialidad();
        Console.WriteLine("============================================");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void MostrarEspecialidad()
    {
        Console.Clear();
        if (!especialidadRegistrada)
        {
            Console.WriteLine("No se ha registrado ninguna especialidad todavia.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("============================================");
        Console.WriteLine("          DETALLES DE LA ESPECIALIDAD       ");
        Console.WriteLine("============================================");
        ImprimirDetallesEspecialidad();
        Console.WriteLine("============================================");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadLine();
    }

    static void ImprimirDetallesEspecialidad()
    {
        Console.WriteLine($"Especialidad: {nombreEspecialidad}");
        Console.WriteLine($"Medicos Asignados: {medicosAsignados}");
        Console.WriteLine($"Consultorios Disponibles: {consultoriosDisponiblesEsp}");
        Console.WriteLine($"Responsable del Area: {responsableArea}");
    }

static void Main(string[] args)
    {
        int opcion = 0;
        do
        {
            Console.WriteLine("============================================");
            Console.WriteLine("     BIENVENIDO A CLINICA MEDICA UNICAES    ");
            Console.WriteLine("           Sistema Administrativo           ");
            Console.WriteLine("============================================");

            Console.WriteLine("\n1. Administracion de Pacientes");
            Console.WriteLine("2. Administracion de Medicos");
            Console.WriteLine("3. Administracion de Consultorios");
            Console.WriteLine("4. Administracion de Citas");
            Console.WriteLine("5. Administracion de Especialidades");
            Console.WriteLine("6. Salir");
            Console.Write("Ingrese una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: Ingrese un numero valido. Presione cualquier tecla para reintentar.");
                Console.ReadLine();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    PacienteMenu();
                    break;
                case 2:
                    MedicoMenu();
                    break;
                case 3:
                    ConsultorioMenu();
                    break;
                case 4:
                    CitaMenu();
                    break;
                case 5:
                    EspecialidadMenu();
                    break;
                case 6:
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Intente nuevamente.");
                    break;
            }
        } while (opcion != 6);
    }
}
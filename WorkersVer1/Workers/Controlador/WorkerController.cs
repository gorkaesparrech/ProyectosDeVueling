using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Banco_Ver3.Workers.Clases;

namespace Banco_Ver3.Workers.Controlador
{
    internal class WorkerController
    {
        bool salir = false;
        int option;

        List<ItWorker> workers = new List<ItWorker>();
        List<Team> teams = new List<Team>();
        List<ItTask> tasks = new List<ItTask>();

        public WorkerController()
        { }

        //Menu
        public void ShowMenu()
        {
            Console.WriteLine("=============================");
            Console.WriteLine("Worker administration");
            Console.WriteLine("1 - Register new IT worker");
            Console.WriteLine("2 - Register new Team");
            Console.WriteLine("3 - Register new Task");
            Console.WriteLine("4 - List all Team names");
            Console.WriteLine("5 - List team members by team name");
            Console.WriteLine("6 - List unassigned tasks");
            Console.WriteLine("7 - List tasks assignments by team name");
            Console.WriteLine("8 - Assign IT worker to a team as manager");
            Console.WriteLine("9 - Assignt IT worker to a team as technician");
            Console.WriteLine("10 - Assign Task to IT worker");
            Console.WriteLine("11 - Unregister IT worker");
            Console.WriteLine("12 - Exit");
            Console.WriteLine("=============================");
        }

        //Switch
        public void Selectmenu()
        {
            salir = false;
            while (salir == false)
            {
                ShowMenu();
                try
                {
                    option = int.Parse(Console.ReadLine());
                    switch (option)
                    {
                        case 1:
                            RegisterItWorker();
                            break;

                        case 2:
                            RegisterNewTeam();
                            break;

                        case 3:
                            RegisterNewTask();
                            break;

                        case 4:
                            ListAllTeamNames();
                            break;

                        case 5:
                            ListWorkersByTeamName();
                            break;

                        case 6:
                            ListUnassignedTasks();
                            break;

                        case 7:
                            listTasksByName();
                            break;

                        case 8:
                            AssignWorkerAsManager();
                            break;

                        case 9:
                            AssignWorkerToTeam();
                            break;

                        case 10:
                            AssignTaskToWorker();
                            break;

                        case 11:
                            UnlistWorker();
                            break;
                    }
                }
                catch (Exception e)
                {
                    Console.Clear();
                    Console.WriteLine("El dato introducido no es correcto, por favor, introduzcalo de nuevo.");
                }
                Console.Clear();
            }
        }

        public void RegisterItWorker()
        {
            Console.Clear();
            string name;
            string surname;
            DateTime birth;
            DateTime leave;
            int exp;
            bool mas = false;
            List<string> teconologias = new List<string>();

            string nivel = "Junior";

            Console.WriteLine("Introduce el nombre");
            name = Console.ReadLine();

            Console.WriteLine("Introduce el apellido");
            surname = Console.ReadLine();

            Console.WriteLine("Introduce la fecha de nacimiento");
            birth = DateTime.Parse(Console.ReadLine());

            int edad = DateTime.Now.Year - birth.Year;

            Console.WriteLine("Introduce la fecha de partida");
            leave = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Introduce tus años de experiencia");
            exp = int.Parse(Console.ReadLine());

            if (exp <= 1)
                nivel = "Junior";
            if (exp >= 2 && exp <= 4)
                nivel = "Medium";
            if (exp >= 5)
                nivel = "Senior";

            try
            {
                while (mas == false)
                {
                    Console.WriteLine("Introduce el número de la teconología que conozcas, si no hay más, introduce 0:");

                    Console.WriteLine("1 - JavaScript");
                    Console.WriteLine("2 - Php");
                    Console.WriteLine("3 - C#");
                    Console.WriteLine("4 - SQL");
                    switch (int.Parse(Console.ReadLine()))
                    {
                        case 1:
                            teconologias.Add("JavaScript");
                            break;

                        case 2:
                            teconologias.Add("Php");
                            break;

                        case 3:
                            teconologias.Add("C#");
                            break;

                        case 4:
                            teconologias.Add("SQL");
                            break;
                        case 0:
                            mas = true;
                            break;
                    }
                }
            }
            catch
            {
                Console.WriteLine("Por favor, introduce un dato correcto");
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadLine();
            }

            if (edad < 18)
                Console.WriteLine("Este usuario no puede ser un trabajador");
            else
            {
                ItWorker newWorker = new ItWorker(name, surname, birth, leave, exp, teconologias, nivel);
                workers.Add(newWorker);
                Console.WriteLine("Trabajador creado");
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadLine();
            }
        }

        public void RegisterNewTeam()
        {
            Console.Clear();
            int countWorkers = 0;
            string tName;
            int managerSelect;
            bool valido = false;
            Team team = new();

            Console.WriteLine("Introduce un nombre para el equipo");
            tName = Console.ReadLine();

            while (valido != true)
            {
                Console.WriteLine("Introduce un número para seleccionar el manager");
                foreach (ItWorker worker in workers)
                {
                    if (worker.Level == "Senior")
                    {
                        Console.WriteLine("VALIDO: " + worker.Id + " " + worker.Name + " " + worker.Surname);
                    }
                    else
                    {
                        Console.WriteLine("INVALIDO: " + worker.Id + " " + worker.Name + " " + worker.Surname);
                    }
                    countWorkers++;
                }
                managerSelect = int.Parse(Console.ReadLine());
                foreach (ItWorker candidate in workers)
                {
                    if (candidate.Id == managerSelect)
                    {
                        if (candidate.Level == "Senior")
                        {
                            team = new Team(tName, candidate);
                            valido = true;
                        }
                    }
                }
                Console.Clear();
            }
            teams.Add(team);
            Console.WriteLine("Grupo creado");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void RegisterNewTask()
        {
            Console.Clear();
            string description;
            string technology = "JavaScript";
            string status = "To do";

            Console.WriteLine("Introduce una descripción");
            description = Console.ReadLine();
            Console.WriteLine("Introduce el número del cual será la tarea:");
            Console.WriteLine("1 - JavaScript");
            Console.WriteLine("2 - Php");
            Console.WriteLine("3 - C#");
            Console.WriteLine("4 - SQL");
            switch (int.Parse(Console.ReadLine()))
            {
                case 1:
                    technology = "JavaScript";
                    break;

                case 2:
                    technology = "Php";
                    break;

                case 3:
                    technology = "C#";
                    break;

                case 4:
                    technology = "SQL";
                    break;
            }

            Console.WriteLine("Selecciona el estado");
            Console.WriteLine("Introduce el número del cual será la tarea:");
            Console.WriteLine("1 - To do");
            Console.WriteLine("2 - Doing");
            Console.WriteLine("3 - Done");
            switch (int.Parse(Console.ReadLine()))
            {
                case 1:
                    status = "To do";
                    break;

                case 2:
                    status = "Doing";
                    break;

                case 3:
                    status = "Done";
                    break;
            }
            ItTask itTask = new ItTask(description, technology, status);
            tasks.Add(itTask);
            Console.WriteLine("Tarea creada");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void ListAllTeamNames()
        {
            Console.Clear();
            foreach (Team team in teams)
            {
                Console.WriteLine(team.Name);
            }

            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void ListWorkersByTeamName()
        {
            try
            {
                Console.Clear();
                int teamName;
                int count = 0;
                foreach (Team team in teams)
                {
                    Console.WriteLine(count + " " + team.Name);
                }

                Console.WriteLine("Escribe el numero del equipo a mostrar");
                teamName = int.Parse(Console.ReadLine());
                if (teams[teamName].Technicians.Count > 0)
                {
                    foreach (ItWorker worker in teams[teamName].Technicians)
                    {
                        Console.WriteLine(worker.Name);
                    }
                }
                Console.WriteLine("Presione cualquier tecla para continuar");
                Console.ReadLine();
            }
            catch
            {
                Console.WriteLine("Por favor introduce datos correctos");
            }
        }

        public void ListUnassignedTasks()
        {
            foreach (ItTask itask in tasks)
            {
                if (itask.IdWorker == -1)
                {
                    Console.WriteLine(itask.Id + " " + itask.Description);
                }
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void listTasksByName()
        {
            foreach (ItTask itask in tasks)
            {
                if (itask.IdWorker != -1)
                {
                    Console.WriteLine(itask.Id + " " + itask.Description+" ");

                    Console.WriteLine(workers.FirstOrDefault(i => i.Id == itask.IdWorker).Name + " "+ (workers.FirstOrDefault(i => i.Id == itask.IdWorker).Surname));
                }
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void AssignWorkerAsManager()
        {
            bool validacion = true;

            while (validacion)
            {
                int eleccionTeam;
                int eleccionWorker;
                try
                {
                    int contador = 0;
                    foreach (Team team in teams)
                    {
                        Console.WriteLine(contador + " " + team.Name);
                        contador++;
                    }
                    Console.WriteLine("Escribe el número de un equipo");
                    eleccionTeam = int.Parse(Console.ReadLine());
                    int contador2 = 0;
                    foreach (ItWorker worker in workers)
                    {
                        Console.WriteLine(contador2 + " " + worker.Name + " " + worker.Level);
                        contador2++;
                    }
                    Console.WriteLine("Escribe el número de un trabajador");
                    eleccionWorker = int.Parse(Console.ReadLine());

                    if (workers[eleccionWorker].Level == "Senior")
                    {
                        teams[eleccionTeam].Manager = workers[eleccionWorker];
                        validacion = false;
                    }
                    else
                    {
                        Console.WriteLine("No es un trabajador válido");
                        Console.WriteLine("Presione cualquier tecla para continuar");
                        Console.ReadLine();
                    }
                }
                catch
                {
                    Console.WriteLine("Por favor introduce un valor válido");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void AssignWorkerToTeam()
        {
            bool validacion = true;

            while (validacion)
            {
                int eleccionTeam;
                int eleccionWorker;
                try
                {
                    int contador = 0;
                    foreach (Team team in teams)
                    {
                        Console.WriteLine(contador + " " + team.Name);
                        contador++;
                    }
                    Console.WriteLine("Escribe el número de un equipo");
                    eleccionTeam = int.Parse(Console.ReadLine());
                    int contador2 = 0;
                    foreach (ItWorker worker in workers)
                    {
                        Console.WriteLine(contador2 + " " + worker.Name);
                        contador2++;
                    }
                    Console.WriteLine("Escribe el número de un trabajador");
                    eleccionWorker = int.Parse(Console.ReadLine());
                    teams[eleccionTeam].Technicians.Add(workers[eleccionWorker]);
                    validacion = false;
                }
                catch
                {
                    Console.WriteLine("Por favor introduce un valor válido");
                    Console.WriteLine("Presione cualquier tecla para continuar");
                    Console.ReadLine();
                }
            }
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }

        public void AssignTaskToWorker()
        {
            bool validacion = true;

            while (validacion)
            {
                int eleccionTask;
                int eleccionWorker;
                bool validuser = false;
                try
                {
                    int contador = 0;
                    foreach (ItTask itask in tasks)
                    {
                        Console.WriteLine(contador + " " + itask.Description);
                        contador++;
                    }
                    Console.WriteLine("Escribe el número de una tarea");
                    eleccionTask = int.Parse(Console.ReadLine());
                    int contador2 = 0;
                    foreach (ItWorker worker in workers)
                    {
                        Console.WriteLine(contador2 + " " + worker.Name + " ");
                        Console.WriteLine("Tecnologías que conoce:");
                        foreach(string tecnologia in worker.TechKnowledge)
                        {
                            Console.WriteLine(tecnologia);
                        }
                        contador2++;
                        Console.WriteLine("");
                    }
                    Console.WriteLine("Escribe el número de un trabajador");
                    eleccionWorker = int.Parse(Console.ReadLine());

                    foreach(string tec in workers[eleccionWorker].TechKnowledge)
                    {
                        if(tec == tasks[eleccionTask].Technology)
                        {
                            validuser = true;
                        }
                    }
                    if (tasks[eleccionTask].Status != "Done")
                    {
                        if (validuser)
                        {
                            tasks[eleccionTask].IdWorker = workers[eleccionWorker].Id;
                            validacion = false;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Esta tarea ya está terminada");
                    }
                }
                catch
                {
                    Console.WriteLine("Por favor introduce un valor válido");
                }
            }
            Console.WriteLine("Tarea asignada");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }
        public void UnlistWorker()
        {
            int workerSelect;
            foreach (ItWorker worker in workers)
            {
                Console.WriteLine(worker.Id + " " + worker.Name+" "+worker.Surname);
            }

            Console.WriteLine("Escribe el número del trabajador que deseas eliminar");
            workerSelect = int.Parse(Console.ReadLine());

            workers.RemoveAll(t => t.Id == workerSelect);
            Console.WriteLine("Usuario borrado");
            Console.WriteLine("Presione cualquier tecla para continuar");
            Console.ReadLine();
        }
    }
}




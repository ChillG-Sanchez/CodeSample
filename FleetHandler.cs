using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZH2Gyak1
{
    internal class FleetHandler
    {
        private List<Spaceship> spaceShips;
        private DateTime actualDate;

        public FleetHandler(string fileName)
        {
            spaceShips = new List<Spaceship>();

            string[] lines = File.ReadAllLines(fileName);

            actualDate = DateTime.ParseExact(
                lines[0],
                "yyyy-MM-dd",
                null);

            for (int i = 1; i < lines.Length; i++)
            {
                spaceShips.Add(new Spaceship(lines[i]));
            }
        }

        public int TotalShipCount
        {
            get 
            {
                return spaceShips.Count;
            }
        }

        public bool HasAnyDeceasedCrew
        {
            get
            {
                foreach (Spaceship spaceship in spaceShips)
                {
                    if (spaceship.CrewStatus == CrewStatusType.Deceased)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public double AverageCargo(ShipClassType shipClass)
        {
            double total = 0;
            int shipCount = 0;

            foreach (Spaceship spaceship in spaceShips)
            {
                if (spaceship.ClassType == shipClass)
                {
                    total += spaceship.CargoMass;
                    shipCount++;
                }
            }

            return total / shipCount;
        }

        private bool IsHighRisk(Spaceship spaceship)
        {
            return (spaceship.ClassType == ShipClassType.Cargo
                || spaceship.ClassType == ShipClassType.Research
                && spaceship.NeedsRescue(actualDate));
        }

        public Spaceship[] GetShipsGroupByRisk()
        {
            Spaceship[] ships = new Spaceship[spaceShips.Count];
            
            int index = 0;

            foreach (Spaceship spaceship in spaceShips)
            {
                if (IsHighRisk(spaceship))
                {
                    ships[index] = spaceship;
                    index++;
                }
            }

            foreach (Spaceship spaceship in spaceShips)
            {
                if (!IsHighRisk(spaceship))
                {
                    ships[index] = spaceship;
                    index++;
                }
            }

            return ships;
        }

        public string GetLargestCrewData(CrewStatusType status)
        {
            Spaceship spaceShip = null;

            foreach(Spaceship spaceship in spaceShips)
            {
                if (spaceship.CrewStatus == status)
                {
                    if (spaceship == null
                        || spaceship.CrewNumber > spaceShip.CrewNumber)
                    {
                        spaceShip = spaceship;
                    }
                }
            }

            if (spaceShip == null)
            {
                return "";
            }

            return spaceShip.GetStatusReport(actualDate);
        }

        public void GenerateReport()
        {
            Console.WriteLine($"Current date is {actualDate}.");
            Console.WriteLine($"Total ship count is {TotalShipCount}");
            Console.WriteLine($"Average cargo by ship types:");

            foreach (ShipClassType type in Enum.GetValues<ShipClassType>())
            {
                Console.WriteLine($"  {type}:  {AverageCargo(type)}");
            }

            Console.WriteLine("Detailed info sorted by risk:");

            Spaceship[] sortedShips = GetShipsGroupByRisk();

            foreach (Spaceship spaceShip in sortedShips)
            {
                Console.WriteLine(spaceShip.GetStatusReport(actualDate));
            }
        }
    }
}

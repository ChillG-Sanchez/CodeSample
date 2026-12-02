using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZH2Gyak1
{
    internal class Spaceship
    {
        private string name;
        private ShipClassType classType;
        private int crewNumber;
        private CrewStatusType crewStatus;
        private int cargoMass;
        private DateTime lastMessage;

        public string Name
        {
            get { return name; }                                 
        }

        public ShipClassType ClassType
        {
            get { return classType; }
        }

        public int CrewNumber
        {
            get { return crewNumber; }
        }

        public CrewStatusType CrewStatus
        {
            get { return crewStatus; }
        }

        public int CargoMass
        {
            get { return cargoMass; }
        }

        public DateTime LastMessage
        {
            get { return lastMessage; }
        }

        public Spaceship(string CharChain)
        {
            string[] data = CharChain.Split(';');

            name = data[0];
            classType = Enum.Parse<ShipClassType>(data[1]);
            crewNumber = int.Parse(data[2]);
            crewStatus = Enum.Parse<CrewStatusType>(data[3]);
            cargoMass = int.Parse(data[4]);
            lastMessage = DateTime.ParseExact(data[5], "yyyy-MM-dd", null);

        }

        private int DaysSinceLastMessage(DateTime date)
        {
            return (date - lastMessage).Days;
        }

        public bool NeedsRescue(DateTime date)
        {
            int days = DaysSinceLastMessage(date);

            return crewStatus == CrewStatusType.MissingInAction
                || crewStatus == CrewStatusType.Deceased
                || (crewStatus == CrewStatusType.Active
                    && days > 30)
                || (crewStatus == CrewStatusType.InCryosleep
                    && days > 3650);
        }

        public override string ToString()
        {
            return $"{Name} ({ClassType})";
        }

        public string GetStatusReport(DateTime date)
        {
            return $"=== {ToString()} ===\n" +
                $"\tCrew: {crewNumber} ({crewStatus})\n" +
                $"\tLast message: {DaysSinceLastMessage(date)} days\n" +
                $"\tRescue needed: {(NeedsRescue(date) ? "Yes" : "No")}";
        }
    }
}

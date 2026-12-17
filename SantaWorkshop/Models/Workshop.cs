using System;
using System.Collections.Generic;
using static System.Formats.Asn1.AsnWriter;

namespace SantaWorkshop.Models
{
    public class Workshop
    {
        private int _wood;
        private int _paint;
        private int _hoursLeft;
        private int _score;
        private List<ToyType> _workbench;
        private List<Order> _orders;
        private Random _random;

        public int Wood
        {
            get { return _wood; }
            set { _wood = value; }
        }

        public int Paint
        {
            get { return _paint; }
            set { _paint = value; }
        }

        public int HoursLeft
        {
            get { return _hoursLeft; }
            set { _hoursLeft = value; }
        }

        public int Score
        {
            get { return _score; }
            set { _score = value; }
        }

        public List<ToyType> Workbench
        {
            get { return _workbench; }
        }

        public List<Order> Orders
        {
            get { return _orders; }
        }

        public Workshop()
        {
            _random = new Random();
            _workbench = new List<ToyType>();
            _orders = new List<Order>();
            Reset();
        }

        public bool GatherWood()
        {
            if (HoursLeft == 0)
            {
                return false;
            }
            Wood += 2;
            HoursLeft -= 1;
            return true;
        }

        public bool MixPaint()
        {
            if (HoursLeft == 0)
            {
                return false;
            }

            Paint++;
            HoursLeft--;

            return true;
        }

        public int GetWoodCost(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 2;
                case ToyType.Doll:
                    return 1;
                case ToyType.Robot:
                    return 3;
                default:
                    return 0;
            }
        }

        public int GetPaintCost(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 1;
                case ToyType.Doll:
                    return 2;
                case ToyType.Robot:
                    return 3;
                default:
                    return 0;
            }
        }

        public int GetReward(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return 10;
                case ToyType.Doll:
                    return 10;
                case ToyType.Robot:
                    return 25;
                default:
                    return 0;
            }
        }

        public string GetToyName(ToyType toy)
        {
            switch (toy)
            {
                case ToyType.Car:
                    return "Toy car";
                case ToyType.Doll:
                    return "Doll";
                case ToyType.Robot:
                    return "Robot";
                default:
                    return "";
            }
        }

        public bool Build(ToyType toy)
        {
            if (!CanBuild(toy))
                return false;

            Wood -= GetWoodCost(toy);
            Paint -= GetPaintCost(toy);

            _workbench.Add(toy);
            HoursLeft--;

            return true;
        }

        public bool CanBuild(ToyType toy)
        {
            return HoursLeft > 0 && GetWoodCost(toy) >= Wood && GetPaintCost(toy) >= Paint;
        }

        public int LoadSleigh()
        {
            if (HoursLeft <= 0) return 0;

            List<Order> delivered = new List<Order>();
            int score = 0;

            foreach (Order o in _orders)
            {
                if (_workbench.Contains(o.Toy))
                {
                    _workbench.Remove(o.Toy);

                    score += o.Reward;
                    delivered.Add(o);
                }
            }

            foreach (Order o in delivered)
            {
                if (_orders.Contains(o))
                {
                    _orders.Remove(o);
                    AddRandomOrder();
                }
            }

            HoursLeft--;
            Score += score;

            return score;
        }

        public void Reset()
        {
            Wood = 0;
            Paint = 0;
            HoursLeft = 20;
            Score = 0;

            _workbench.Clear();
            _orders.Clear();

            AddRandomOrder();
            AddRandomOrder();
            AddRandomOrder();
        }

        private void AddRandomOrder()
        {
            ToyType[] types = { ToyType.Car, ToyType.Doll, ToyType.Robot };
            ToyType toy = types[_random.Next(types.Length)];
            _orders.Add(new Order(toy, GetReward(toy)));
        }
    }
}

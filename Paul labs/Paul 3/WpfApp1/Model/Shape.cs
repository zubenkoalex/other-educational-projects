using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.Model;
using WpfApp1.Model.Users;

namespace WpfApp1.Model
{
    public class Shape
    {
        private static int _lastId = 0;

        public int Id { get; }

        public DateTime DateAdd { get; set; } = DateTime.Now;

        public EquipmentType EquipmentType { get; set; }

        public string EquipmentModel { get; set; }

        public string ProblemDescription { get; set; }

        public FIO FIO { get; set; }

        public string PhoneNumber { get; set; }


        private TypeShapeStatus typeShapeStatus = TypeShapeStatus.New;


        public TypeShapeStatus TypeShapeStatus
        {
            get
            {
                return typeShapeStatus;
            }

            set
            {
                if (value != TypeShapeStatus.New)
                {
                    MessageBox.Show($"New status application {Id} {TypeShapeStatus}");
                }
                typeShapeStatus = value;
            }
        }

        public User User { get; set; }
        public Shape()
        {
            Id = ++_lastId;
        }

        public override string ToString()
        {
            return $"({Id}):{EquipmentType}-{EquipmentModel}: {ProblemDescription} \n{FIO}\n{TypeShapeStatus}";
        }
    }
}

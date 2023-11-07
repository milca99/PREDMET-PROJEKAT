using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Model
{
    public class PowerEntity
    {
        private long id;
        private string name;
        private double x;
        private double y;
        private int canvasX;
        private int canvasY;
        private int matrixRow;
        private int matrixColumn;

        public PowerEntity()
        {

        }

        public PowerEntity(long id, string name, double x, double y)
        {
            this.id = id;
            this.name = name;
            this.x = x;
            this.y = y;
        }

        public long Id
        {
            get
            {
                return id;
            }

            set
            {
                id = value;
            }
        }

        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                name = value;
            }
        }

        public double X
        {
            get
            {
                return x;
            }

            set
            {
                x = value;
            }
        }

        public double Y
        {
            get
            {
                return y;
            }

            set
            {
                y = value;
            }
        }

        public int CanvasX { get => canvasX; set => canvasX = value; }
        public int CanvasY { get => canvasY; set => canvasY = value; }
        public int MatrixRow { get => matrixRow; set => matrixRow = value; }
        public int MatrixColumn { get => matrixColumn; set => matrixColumn = value; }
    }
}

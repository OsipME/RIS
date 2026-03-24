using System;
using System.Text;

namespace SLNE.Core.Models
{
    public class Matrix
    {
        private double[,] _data;
        private int _rows;
        private int _columns;

        public int Rows => _rows;
        public int Columns => _columns;

        public Matrix(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
                throw new ArgumentException("Размерности матрицы должны быть положительными");

            _rows = rows;
            _columns = columns;
            _data = new double[rows, columns];
        }

        public Matrix(double[,] data)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _rows = data.GetLength(0);
            _columns = data.GetLength(1);
        }

        public double this[int i, int j]
        {
            get => _data[i, j];
            set => _data[i, j] = value;
        }

        public Matrix Clone()
        {
            var result = new Matrix(_rows, _columns);
            for (int i = 0; i < _rows; i++)
                for (int j = 0; j < _columns; j++)
                    result[i, j] = _data[i, j];
            return result;
        }

        public static Matrix Random(int size, double min = -10, double max = 10, int seed = 0)
        {
            var rand = seed == 0 ? new Random() : new Random(seed);
            var result = new Matrix(size, size);

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    result[i, j] = rand.NextDouble() * (max - min) + min;

            return result;
        }

        public bool IsSquare => _rows == _columns;

        public string Serialize()
        {
            var sb = new StringBuilder();
            sb.Append($"{_rows},{_columns};");

            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _columns; j++)
                {
                    sb.Append(_data[i, j].ToString("0.#####"));
                    if (j < _columns - 1) sb.Append(",");
                }
                if (i < _rows - 1) sb.Append("|");
            }

            return sb.ToString();
        }

        public static Matrix Deserialize(string data)
        {
            var parts = data.Split(';');
            var dims = parts[0].Split(',');
            int rows = int.Parse(dims[0]);
            int cols = int.Parse(dims[1]);

            var result = new Matrix(rows, cols);
            var rowsData = parts[1].Split('|');

            for (int i = 0; i < rows; i++)
            {
                var colsData = rowsData[i].Split(',');
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = double.Parse(colsData[j]);
                }
            }

            return result;
        }
    }
}
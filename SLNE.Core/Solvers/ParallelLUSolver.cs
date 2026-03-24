using System;
using System.Threading.Tasks;
using SLNE.Core.Models;
using Matrix = SLNE.Core.Models.Matrix;

namespace SLNE.Core.Solvers
{
    public class ParallelLUSolver : ISolver
    {
        private Matrix _L;
        private Matrix _U;

        public Matrix L => _L?.Clone();
        public Matrix U => _U?.Clone();
        public string MethodName => "LU (многопоточный)";

        public double[] Solve(Matrix A, double[] b)
        {
            if (A == null) throw new ArgumentNullException(nameof(A));
            if (b == null) throw new ArgumentNullException(nameof(b));
            if (!A.IsSquare) throw new ArgumentException("Матрица должна быть квадратной");
            if (A.Rows != b.Length)
                throw new ArgumentException($"Размерность матрицы ({A.Rows}) не соответствует размеру вектора ({b.Length})");

            int n = A.Rows;
            var LU = A.Clone();

            _L = new Matrix(n, n);
            _U = new Matrix(n, n);

            Parallel.For(0, n, i =>
            {
                _L[i, i] = 1.0;
            });

            for (int k = 0; k < n; k++)
            {
                Parallel.For(k, n, j =>
                {
                    double sum = 0.0;
                    for (int s = 0; s < k; s++)
                        sum += _L[k, s] * _U[s, j];
                    _U[k, j] = LU[k, j] - sum;
                });

                if (Math.Abs(_U[k, k]) < 1e-12)
                    throw new InvalidOperationException("Матрица вырожденная (нулевой ведущий элемент)");

                Parallel.For(k + 1, n, i =>
                {
                    double sum = 0.0;
                    for (int s = 0; s < k; s++)
                        sum += _L[i, s] * _U[s, k];
                    _L[i, k] = (LU[i, k] - sum) / _U[k, k];
                });
            }

            double[] y = new double[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0.0;
                for (int j = 0; j < i; j++)
                    sum += _L[i, j] * y[j];
                y[i] = b[i] - sum;
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0.0;
                for (int j = i + 1; j < n; j++)
                    sum += _U[i, j] * x[j];
                x[i] = (y[i] - sum) / _U[i, i];
            }

            return x;
        }
    }
}
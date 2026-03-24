using System;
using SLNE.Core.Models;
using Matrix = SLNE.Core.Models.Matrix;

namespace SLNE.Core.Solvers
{
    public class GaussSolver : ISolver
    {
        public string MethodName => "Метод Гаусса";

        public double[] Solve(Matrix A, double[] b)
        {
            if (A == null) throw new ArgumentNullException(nameof(A));
            if (b == null) throw new ArgumentNullException(nameof(b));

            int n = A.Rows;
            var augmentedMatrix = new double[n, n + 1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    augmentedMatrix[i, j] = A[i, j];
                augmentedMatrix[i, n] = b[i];
            }

            for (int k = 0; k < n - 1; k++)
            {
                int maxRow = k;
                for (int i = k + 1; i < n; i++)
                {
                    if (Math.Abs(augmentedMatrix[i, k]) > Math.Abs(augmentedMatrix[maxRow, k]))
                        maxRow = i;
                }

                if (Math.Abs(augmentedMatrix[maxRow, k]) < 1e-12)
                    throw new InvalidOperationException("Матрица вырожденная");

                if (maxRow != k)
                {
                    for (int j = 0; j < n + 1; j++)
                    {
                        double temp = augmentedMatrix[k, j];
                        augmentedMatrix[k, j] = augmentedMatrix[maxRow, j];
                        augmentedMatrix[maxRow, j] = temp;
                    }
                }

                for (int i = k + 1; i < n; i++)
                {
                    double factor = augmentedMatrix[i, k] / augmentedMatrix[k, k];
                    for (int j = k + 1; j < n + 1; j++)
                    {
                        augmentedMatrix[i, j] -= factor * augmentedMatrix[k, j];
                    }
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                {
                    sum += augmentedMatrix[i, j] * x[j];
                }
                x[i] = (augmentedMatrix[i, n] - sum) / augmentedMatrix[i, i];
            }

            return x;
        }
    }
}
using System;
using Xunit;
using SLNE.Core.Models;
using SLNE.Core.Solvers;
using Matrix = SLNE.Core.Models.Matrix;

namespace SLNE.Tests
{
    public class SolverTests
    {
        [Fact]
        public void LUSolver_SimpleSystem_ReturnsCorrectSolution()
        {
            var solver = new LUSolver();
            var A = new Matrix(new double[,] {
                { 2, 1, 1 },
                { 1, 3, 2 },
                { 1, 2, 3 }
            });
            double[] b = { 4, 6, 7 };
            double[] expected = { 1, 1, 1 };

            var result = solver.Solve(A, b);

            for (int i = 0; i < result.Length; i++)
            {
                Assert.Equal(expected[i], result[i], 5);
            }
        }

        [Fact]
        public void ParallelLUSolver_SimpleSystem_ReturnsCorrectSolution()
        {
            var solver = new ParallelLUSolver();
            var A = new Matrix(new double[,] {
                { 2, 1, 1 },
                { 1, 3, 2 },
                { 1, 2, 3 }
            });
            double[] b = { 4, 6, 7 };
            double[] expected = { 1, 1, 1 };

            var result = solver.Solve(A, b);

            for (int i = 0; i < result.Length; i++)
            {
                Assert.Equal(expected[i], result[i], 5);
            }
        }

        [Fact]
        public void GaussSolver_SimpleSystem_ReturnsCorrectSolution()
        {
            var solver = new GaussSolver();
            var A = new Matrix(new double[,] {
                { 2, 1, 1 },
                { 1, 3, 2 },
                { 1, 2, 3 }
            });
            double[] b = { 4, 6, 7 };
            double[] expected = { 1, 1, 1 };

            var result = solver.Solve(A, b);

            for (int i = 0; i < result.Length; i++)
            {
                Assert.Equal(expected[i], result[i], 5);
            }
        }

        [Fact]
        public void ParallelAndSequentialLU_ProduceSameResults()
        {
            var sequentialSolver = new LUSolver();
            var parallelSolver = new ParallelLUSolver();
            var A = Matrix.Random(50, -10, 10, 123);
            var b = new double[50];
            var rand = new Random(123);
            for (int i = 0; i < 50; i++) b[i] = rand.NextDouble() * 100;

            var sequentialResult = sequentialSolver.Solve(A, b);
            var parallelResult = parallelSolver.Solve(A, b);

            for (int i = 0; i < sequentialResult.Length; i++)
            {
                Assert.Equal(sequentialResult[i], parallelResult[i], 5);
            }
        }

        [Fact]
        public void LUSolver_ThrowsExceptionForSingularMatrix()
        {
            var solver = new LUSolver();
            var A = new Matrix(new double[,] {
                { 1, 2, 3 },
                { 2, 4, 6 },
                { 3, 5, 7 }
            });
            double[] b = { 1, 2, 3 };

            Assert.Throws<InvalidOperationException>(() => solver.Solve(A, b));
        }
    }
}
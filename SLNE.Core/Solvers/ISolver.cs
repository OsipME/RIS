using SLNE.Core.Models;

namespace SLNE.Core.Solvers
{
    public interface ISolver
    {
        double[] Solve(Matrix A, double[] b);
        string MethodName { get; }
    }
}
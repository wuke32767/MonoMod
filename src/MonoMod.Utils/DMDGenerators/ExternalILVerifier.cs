using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace MonoMod.Utils
{
    /// <summary>
    /// An external IL Verifier.
    /// </summary>
    public interface IExternalILVerifier
    {
        /// <summary>
        /// Checks if <paramref name="dmd"/> contains invalid il.
        /// </summary>
        /// <param name="dmd">dmd to check.</param>
        /// <param name="method"><paramref name="dmd"/> generated method, and will be used later.</param>
        /// <exception cref="InvalidProgramException">Thrown if <paramref name="dmd"/> contains invalid il.</exception>
        public void Verify(DynamicMethodDefinition dmd, MethodBase method);
    }
}

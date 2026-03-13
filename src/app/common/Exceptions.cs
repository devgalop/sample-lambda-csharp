using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace deq_lambda_process_manager_stage_1.app.common
{
    public sealed class MissingEnvironmentVariableException : Exception
    {
        public MissingEnvironmentVariableException(string variableName)
            : base($"No se ha configurado la variable de entorno [{variableName}]")
        {
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace Application
{//result sirve para devolver un resultado de una operación, indicando si fue exitosa o no, junto con un mensaje y un código de estado.
    public record Result(bool Success, string Message="", int Code=200)
    {
        // Renombrado para evitar conflicto con la propiedad 'Success'
        // el codigo 200 indica que la operación fue exitosa
        public static Result FromSuccess(string msg = "operacion exitosa") => new Result(true, msg, 200);
        //el codigo 400 indica que la operación falló
        public static Result FromFailure(string msg = "operacion fallida", int code = 400) => new Result(false, msg, code);
    }
}

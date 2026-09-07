using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.UserDto
{
    public class UserResponseDto//sirve para retornar os dados do usuário
                                //no hay create ni update porque ya estarian cargados desde la base de datos, solo se necesita retornar los datos del usuario
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        // sirve para mostrar datos sin contraseña, ya que la contraseña no se debe mostrar por seguridad
    }
}

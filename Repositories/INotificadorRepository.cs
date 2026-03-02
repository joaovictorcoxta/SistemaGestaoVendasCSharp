using System;
using System.Collections.Generic;
using System.Text;

namespace Desafio3.Repositories;

public interface INotificadorRepository
{
    void Enviar(string mensagem);
}

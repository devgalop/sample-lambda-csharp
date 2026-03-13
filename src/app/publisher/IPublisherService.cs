namespace deq_lambda_process_manager_stage_1.app.publisher
{
    /// <summary>
    /// Representa un mensaje valido para ser enviado.
    /// </summary>
    public interface IMessage
    {
        /// <summary>
        /// Serializa el mensaje a un formato valido para ser enviado.
        /// </summary>
        /// <returns>Mensaje serializado</returns>
        string Serialize();
    }

    /// <summary>
    /// Interfaz para el servicio de publicación de mensajes.
    /// </summary>
    public interface IPublisherService
    {
        /// <summary>
        /// Envía un mensaje a un destino configurado.
        /// </summary>
        /// <param name="message">Mensaje a enviar</param>
        /// <returns>Identificador del mensaje enviado</returns>
        Task<string> SendAsync(IMessage message);
    }
}
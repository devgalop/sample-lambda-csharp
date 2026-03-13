# Función Lambda: Orquestador de proceso

## Variables de entorno

| Nombre | Descripción |
| :----- | :---------- |
| USER_ACCESS_KEY | AccessKey provista para el acceso a las colas SQS |
| USER_SECRET_KEY | SecretKey provista para el acceso a las colas SQS |
| DATABASE_CONNECTION_STRING | Cadena de conexión hacía la base de datos de Data |
| AWS_DESTINATION_QUEUE_URL | Url de la cola destino |
| PROCESS_STATE | Tipo de proceso (CREATE_JSON_DIAN, VALIDATE_DOCUMENT, CREATE_JSON_COMPOSER, COMPOSE_DOCUMENT, SEND_DOCUMENT) |

## Prerequisitos

- **Instalar templates para funciones lambdas**

  ```bash
  dotnet new install Amazon.Lambda.Templates 
  ```

- **Instalar las herramientas de lambdas**

  ```bash
  dotnet tool install -g Amazon.Lambda.Tools
  ```

- **Instalar la AWS Mock Tool**: Valida las versiones disponibles [Versiones de la herramienta](https://github.com/aws/aws-lambda-dotnet/blob/master/Tools/LambdaTestTool/README.md)

  ```bash
  # Reemplaza la version que usas de NET
  dotnet tool install -g Amazon.Lambda.TestTool-8.0
  ```

## Probar lambda en entorno local

Para probar la función lambda en el entorno local, se debe configurar en la raiz del proyecto un archivo `launchSettings.json` con el siguiente contenido:

```json
{
  "profiles": {
    "Test": {
      "commandName": "Executable",
      "executablePath": "%USERPROFILE%\\.dotnet\\tools\\dotnet-lambda-test-tool-8.0.exe", // Reemplaza la version que usas de NET
      "commandLineArgs": "--port 5050",
      "workingDirectory": ".\\bin\\$(Configuration)\\net8.0" // Reemplaza la version que usas de NET
    }
  }
}
```

Si el proyecto cuenta con variables de entorno, se pueden configurar en el mismo archivo `launchSettings.json` de la siguiente manera:

```json
{
  "profiles": {
    "Test": {
      "commandName": "Executable",
      "executablePath": "%USERPROFILE%\\.dotnet\\tools\\dotnet-lambda-test-tool-8.0.exe", // Reemplaza la version que usas de NET
      "commandLineArgs": "--port 5050",
      "workingDirectory": ".\\bin\\$(Configuration)\\net8.0", // Reemplaza la version que usas de NET
      "environmentVariables": {
        "USER_ACCESS_KEY": "your_access_key",
        "USER_SECRET_KEY": "your_secret_key",
        "DATABASE_CONNECTION_STRING": "your_connection_string",
        "AWS_DESTINATION_QUEUE_URL": "your_queue_url",
        "PROCESS_STATE": "CREATE_JSON_DIAN"
      }
    }
  }
}
```

Si no deseas configurar las variables de entorno en el archivo, se pueden configurar como secretos de usuario utilizando el siguiente comando:

```bash
dotnet user-secrets set "USER_ACCESS_KEY" "your_access_key"
dotnet user-secrets set "USER_SECRET_KEY" "your_secret_key"
dotnet user-secrets set "DATABASE_CONNECTION_STRING" "your_connection_string"
dotnet user-secrets set "AWS_DESTINATION_QUEUE_URL" "your_queue_url"
dotnet user-secrets set "PROCESS_STATE" "CREATE_JSON_DIAN"
```

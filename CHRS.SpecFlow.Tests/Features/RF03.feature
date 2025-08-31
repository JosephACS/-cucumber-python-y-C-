Feature: Registro de usuario
  Como administrador del sistema
  Quiero poder registrar nuevos usuarios
  Para gestionar los accesos al sistema

@registroUsuario
Scenario: Crear usuario válido
  Given el administrador está autenticado
  When ingresa los datos del nuevo usuario
  Then el sistema guarda el usuario correctamente

@registroUsuario @error
Scenario: Intentar crear usuario sin autenticación
  Given el administrador no está autenticado
  When intenta ingresar datos del nuevo usuario
  Then el sistema muestra error de autenticación

@registroUsuario
Scenario: Crear usuario con todos los campos requeridos
  Given el administrador está autenticado
  When ingresa el nombre "Juan Pérez"
  And ingresa el email "juan.perez@email.com"
  And ingresa el rol "Editor"
  And confirma el registro
  Then el usuario es guardado con éxito
  And recibe un email de confirmación
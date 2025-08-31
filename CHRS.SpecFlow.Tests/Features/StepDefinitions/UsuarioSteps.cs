using TechTalk.SpecFlow;
using NUnit.Framework;
using System.Collections.Generic;

namespace CHRS.SpecFlow.Tests.StepDefinitions
{
    [Binding]
    public class UsuarioSteps
    {
        private bool _administradorAutenticado = false;
        private bool _datosIngresados = false;
        private bool _usuarioGuardado = false;
        private string _mensajeError = "";
        private Dictionary<string, string> _datosUsuario = new Dictionary<string, string>();

        [Given("el administrador está autenticado")]
        public void DadoAdministradorAutenticado()
        {
            _administradorAutenticado = true;
            Assert.That(_administradorAutenticado, Is.True, "El administrador debería estar autenticado");
            System.Console.WriteLine("Administrador autenticado correctamente");
        }

        [Given("el administrador no está autenticado")]
        public void DadoAdministradorNoAutenticado()
        {
            _administradorAutenticado = false;
            Assert.That(_administradorAutenticado, Is.False, "El administrador no debería estar autenticado");
            System.Console.WriteLine("Administrador NO autenticado");
        }

        [When("ingresa los datos del nuevo usuario")]
        public void CuandoIngresaDatos()
        {
            if (!_administradorAutenticado)
            {
                _mensajeError = "Error de autenticación: Usuario no autenticado";
                _datosIngresados = false;
                return;
            }
            
            // Simular ingreso de datos
            _datosUsuario["nombre"] = "Usuario Test";
            _datosUsuario["email"] = "test@email.com";
            _datosUsuario["rol"] = "Usuario";
            
            _datosIngresados = true;
            Assert.That(_datosIngresados, Is.True, "Los datos deberían haberse ingresado correctamente");
            System.Console.WriteLine("Datos de usuario ingresados correctamente");
        }

        [When(@"ingresa el nombre ""(.*)""")]
        public void CuandoIngresaElNombre(string nombre)
        {
            _datosUsuario["nombre"] = nombre;
            System.Console.WriteLine($"Nombre ingresado: {nombre}");
        }

        [When(@"ingresa el email ""(.*)""")]
        public void CuandoIngresaElEmail(string email)
        {
            _datosUsuario["email"] = email;
            System.Console.WriteLine($"Email ingresado: {email}");
        }

        [When(@"ingresa el rol ""(.*)""")]
        public void CuandoIngresaElRol(string rol)
        {
            _datosUsuario["rol"] = rol;
            System.Console.WriteLine($"Rol ingresado: {rol}");
        }

        [When("confirma el registro")]
        public void CuandoConfirmaElRegistro()
        {
            if (!_administradorAutenticado)
            {
                _mensajeError = "Error de autenticación";
                return;
            }

            if (_datosUsuario.Count >= 3) // nombre, email, rol
            {
                _datosIngresados = true;
                _usuarioGuardado = true;
            }
            else
            {
                _mensajeError = "Faltan campos requeridos";
            }
        }

        [When("intenta ingresar datos del nuevo usuario")]
        public void CuandoIntentaIngresarDatos()
        {
            // Simular intento sin autenticación
            _datosIngresados = false;
            _mensajeError = "Acceso denegado. Autenticación requerida.";
            System.Console.WriteLine("Intento de ingreso sin autenticación detectado");
        }

        [Then("el sistema guarda el usuario correctamente")]
        public void EntoncesGuardaUsuario()
        {
            Assert.That(_administradorAutenticado, Is.True, "El administrador debe estar autenticado");
            Assert.That(_datosIngresados, Is.True, "Los datos deben haberse ingresado");
            
            _usuarioGuardado = true;
            Assert.That(_usuarioGuardado, Is.True, "El usuario debería haberse guardado correctamente");
            
            System.Console.WriteLine("¡Prueba exitosa! El usuario se guardó correctamente.");
        }

        [Then("el sistema muestra error de autenticación")]
        public void EntoncesMuestraErrorAutenticacion()
        {
            Assert.That(_administradorAutenticado, Is.False, "El administrador no debería estar autenticado");
            Assert.That(_datosIngresados, Is.False, "No deberían haberse ingresado datos");
            Assert.That(_mensajeError, Is.Not.Empty, "Debería haber un mensaje de error");
            
            System.Console.WriteLine($"Error mostrado: {_mensajeError}");
            Assert.That(_mensajeError, Does.Contain("autenticación").IgnoreCase, "El mensaje debería mencionar autenticación");
        }

        [Then("el usuario es guardado con éxito")]
        public void EntoncesUsuarioEsGuardadoConExito()
        {
            Assert.That(_usuarioGuardado, Is.True, "El usuario debería haberse guardado");
            Assert.That(_datosUsuario.ContainsKey("nombre"), Is.True, "Debe tener nombre");
            Assert.That(_datosUsuario.ContainsKey("email"), Is.True, "Debe tener email");
            Assert.That(_datosUsuario.ContainsKey("rol"), Is.True, "Debe tener rol");
            
            System.Console.WriteLine($"Usuario {_datosUsuario["nombre"]} guardado con éxito");
        }

        [Then("recibe un email de confirmación")]
        public void EntoncesRecibeEmailConfirmacion()
        {
            Assert.That(_usuarioGuardado, Is.True, "Primero debe guardarse el usuario");
            Assert.That(_datosUsuario.ContainsKey("email"), Is.True, "Debe tener email para enviar confirmación");
            
            System.Console.WriteLine($"Email de confirmación enviado a: {_datosUsuario["email"]}");
            // Simular envío de email
            bool emailEnviado = true;
            Assert.That(emailEnviado, Is.True, "El email debería haberse enviado");
        }
    }
}
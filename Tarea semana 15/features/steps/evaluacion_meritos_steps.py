from behave import given, when, then

@given('que el postulante tiene {puntos:d} puntos por experiencia')
def step_impl(context, puntos):
    # Inicializar el puntaje si no existe
    if not hasattr(context, 'puntaje'):
        context.puntaje = {
            "experiencia": 0,
            "formacion": 0,
            "publicaciones": 0,
            "total": 0
        }
    context.puntaje["experiencia"] = puntos

@given('tiene {puntos:d} puntos por formación académica')
def step_impl(context, puntos):
    context.puntaje["formacion"] = puntos

@given('tiene {puntos:d} puntos por publicaciones')
def step_impl(context, puntos):
    context.puntaje["publicaciones"] = puntos

@when('se calcula el puntaje total')
def step_impl(context):
    context.puntaje["total"] = (
        context.puntaje["experiencia"] + 
        context.puntaje["formacion"] + 
        context.puntaje["publicaciones"]
    )

@then('el resultado debe ser {total:d} puntos')
def step_impl(context, total):
    assert context.puntaje["total"] == total, (
        f"Esperado {total}, pero se obtuvo {context.puntaje['total']}"
    )
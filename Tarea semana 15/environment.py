def before_scenario(context, scenario):
    # Limpiar el puntaje antes de cada escenario
    context.puntaje = {
        "experiencia": 0,
        "formacion": 0,
        "publicaciones": 0,
        "total": 0
    }
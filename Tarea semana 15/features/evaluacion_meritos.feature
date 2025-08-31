Feature: Evaluar méritos de un postulante

  Scenario: Calcular puntaje total de un postulante
    Given que el postulante tiene 10 puntos por experiencia
    And tiene 5 puntos por formación académica
    And tiene 3 puntos por publicaciones
    When se calcula el puntaje total
    Then el resultado debe ser 18 puntos

  Scenario: Calcular puntaje con valores diferentes
    Given que el postulante tiene 7 puntos por experiencia
    And tiene 4 puntos por formación académica
    And tiene 2 puntos por publicaciones
    When se calcula el puntaje total
    Then el resultado debe ser 13 puntos
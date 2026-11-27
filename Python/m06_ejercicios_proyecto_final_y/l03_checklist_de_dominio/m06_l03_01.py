notas = {
    "Singleton": 3,
    "Strategy": 3,
    "Decorator": 2,
    "Visitor": 1,
    "Event Sourcing": 0,
}

def a_repasar(notas, minimo=2):
    pendientes = [(n, p) for p, n in notas.items() if n < minimo]
    return [p for n, p in sorted(pendientes)]

print("Repasar primero:", a_repasar(notas))
# Repasar primero: ['Event Sourcing', 'Visitor']

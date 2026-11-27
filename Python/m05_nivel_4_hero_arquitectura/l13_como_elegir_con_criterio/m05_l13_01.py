# Solución simple: un if basta
def coste_envio(peso, express):
    if express:
        return 10 + peso * 2
    return 5 + peso

print(coste_envio(3, False))  # 8
print(coste_envio(3, True))   # 16

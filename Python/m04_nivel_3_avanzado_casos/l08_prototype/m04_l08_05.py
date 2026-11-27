import copy

class Caja:
    def __init__(self, items):
        self.items = items

    def clonar(self):
        return copy.deepcopy(self)

original = Caja([1, 2])
clon = original.clonar()
clon.items.append(3)

assert clon.items == [1, 2, 3]
assert original.items == [1, 2]      # independiente
assert clon is not original
print("OK")                          # OK

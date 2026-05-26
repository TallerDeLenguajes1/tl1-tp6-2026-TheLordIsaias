# ¿String es una tipo por valor o un tipo por referencia?
String es un tipo por referencia, es un alias de System.String y que una cadena es un objeto que almacena texto.
# ¿Qué secuencias de escape tiene el tipo string?

| Secuencia | Significado      |
| --------- | ---------------- |
| `\n`      | Salto de línea   |
| `\t`      | Tabulación       |
| `\\`      | Barra invertida  |
| `\"`      | Comillas dobles  |
| `\'`      | Comilla simple   |
| `\0`      | Carácter nulo    |
| `\r`      | Retorno de carro |

# ¿Qué sucede cuando utiliza el carácter @ y $ antes de una cadena de texto?
El carácter @ indica una cadena literal, por lo que no es necesario usar secuencias de escape.
El carácter $ permite realizar interpolación de cadenas, es decir, insertar variables dentro del texto.

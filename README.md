# PulseDiff

**¿Qué cambió en tu PC entre dos momentos?** Compara el uso de RAM y CPU de tus aplicaciones antes y después de abrir un juego, cambiar de navegador o activar una extensión.

[Descargar PulseDiff 1.0 para Windows (ZIP)](https://github.com/iSekro/PulseDiff/releases/download/v1.0.0/PulseDiff-1.0-Windows.zip) · [Cómo se mide](#cómo-se-mide) · [Compilar y probar](#compilar-y-probar)

![Ejemplo con un juego, un navegador y cinco aplicaciones más](https://github.com/iSekro/PulseDiff/releases/download/v1.0.0/demo.png)

## Primera comparación

1. Extrae el ZIP y ejecuta PulseDiff.exe en Windows x64 con .NET Framework 4.8. Funciona sin instalación ni permisos de administrador.
2. Pulsa **Medir A**. Cada medición tarda unos dos segundos.
3. Cambia una sola cosa y espera a que termine de cargar. Pulsa **Medir B**.
4. Ordena por RAM o CPU. **Repetir B** conserva la referencia. **Reiniciar** borra las dos mediciones.

En el ejemplo, el juego suma 3.210 MiB, pero el cambio neto es de 1.895 MiB. El navegador bajó su consumo y el editor se cerró. Mirar solo el total ocultaría esa diferencia.

## Cómo se mide

- Los procesos se agrupan por nombre. Dos ejecutables con el mismo nombre aparecerán juntos.
- La CPU se calcula dividiendo el tiempo de procesador por el tiempo transcurrido y por el número de procesadores lógicos. Pasar de 2 % a 5 % equivale a +3 puntos porcentuales.
- El PID y la hora de inicio identifican cada proceso. Se omiten procesos inaccesibles o que no estén presentes en ambos extremos de una muestra. Un grupo ausente en A o B cuenta como cero en esa columna.
- La RAM mide el conjunto de trabajo al final de la muestra. Sumarlo puede contar varias veces las páginas compartidas. La cifra difiere de la RAM física total en uso.
- Para evaluar una optimización, repite la comparación varias veces con la misma carga. Una diferencia puntual por sí sola no prueba causalidad.

## Privacidad

Todo se procesa en el equipo. PulseDiff no cierra procesos ni queda activo al salir. El CSV contiene nombres de procesos y métricas. Revísalo antes de compartirlo.

## Compilar y probar

En Windows x64, abre PowerShell en la raíz del proyecto y ejecuta

~~~powershell
.\build.ps1
.\bin\PulseDiff.exe
~~~

El script usa el compilador de .NET Framework y ejecuta pruebas de cálculo y una captura real. No descarga paquetes. Para regenerar la imagen de ejemplo, ejecuta el programa con el argumento `--demo` desde la raíz.

[Meter.cs](Meter.cs) contiene el muestreo, la comparación y la exportación. [Dashboard.cs](Dashboard.cs) gestiona la interfaz y [Tests.cs](Tests.cs) comprueba los resultados.

## English

PulseDiff compares two snapshots of Windows process memory and CPU usage. Click **Medir A**, change one thing, then click **Medir B**. Sort by absolute change and export the comparison as CSV. Works offline with a Spanish interface.

MIT · iSekro

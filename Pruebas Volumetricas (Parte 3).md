## 1. Prueba Volumétrica
Es un tipo de prueba no funcional (No es esencial para la funcionalidad del software) pero afecta la experiencia del usuario final. En esta se evalúa el sistema es capaz de manejar grandes volúmenes de datos, manteniendo un rendimiento aceptable y sin fallos o perdidas. Este tipo de enfoque permite verificar el comportamiento del sistema llevándolo al máximo de su capacidad, previniendo fallos de uso en escenarios reales.

### Diferencias respecto a prueba de estrés y prueba de carga
- Las pruebas de carga evalúan el rendimiento del sistema bajo un tráfico esperado (No máximo como en las pruebas volumétricas). Esto facilita la detección de tiempos de respuesta, cuellos de botella, etc.
- Las pruebas de estrés evalúan el sistema bajo condiciones extremas, evaluando cuando este presenta su punto de ruptura y como se recupera de las fallas experimentadas.
- Las pruebas volumétricas examinan el sistema con (como su nombre lo indica) volúmenes grandes de datos, definiendo cuan eficiente es con estos.

## 2. Escenario de pruebas volumétricas

### Caso de uso realista
Se considerará un sistema de facturación cuyos clientes generan 1000 facturas al mes.

El microservicio debe:
- Registrar facturas continuamente.
- Consultar facturas por ID.
- Buscar facturas asociadas a un cliente.

#### Volúmenes de datos propuestos

- Total de facturas en base de datos:
    - 1 millón (escenario inicial)
    - 5 millones (escenario medio)
    - 10 millones (escenario alto)
- Facturas por cliente:
    - Clientes pequeños: 100–1.000 facturas
    - Clientes grandes: 100.000–500.000 facturas
- Transacciones:
    - POST /invoice: 50–100 inserciones por segundo
    - GET /invoice/{id}: 200–300 consultas por segundo
    - GET /invoice/search?client=XYZ: 50 consultas por segundo sobre clientes con alto volumen

### 3. Metricas y KPI's
- **Tiempo de respuesta**:
    - Promedio
- **Throughput**:
    - Requests por segundo por endpoint
- **Tasa de errores**:
    - HTTP 4xx (errores de validación)
    - HTTP 5xx (errores en el servidor)
- **Uso de CPU**:
    - En el contenedor de la API
    - En SQL Server
- **Consumo de memoria (RAM)**:
    - Crecimiento sostenido
- **Tiempo de ejecución de Stored Procedures**
- **Uso de I/O en disco** en SQL Server

#### Herramientas de medición
- **K6**: generación de carga y volumen de datos.
- **SQL Server Profiler**: análisis de ejecución de Stored Procedures.
- **Performance Monitor (PerfMon)**: CPU, memoria, disco.
- **Logs estructurados** en ASP.NET Core con NLog.

## 4. Estrategia de ejecución de la prueba

### Planificación
1. Preparar un entorno lo más similar posible a producción.
2. Cargar previamente la base de datos con los volúmenes definidos.
3. Validar que los índices y Stored Procedures estén correctamente desplegados.
4. Ejecutar pruebas por etapas (Basado en la cantidad de facturas en la DB establecido anteriormente).

### Simulación de alto volumen

- Scripts de carga masiva para insertar facturas usando:
    - Stored Procedures
    - Transacciones controladas
- Uso k6 para:
    - Ejecutar POST masivos
    - Consultas repetitivas por cliente con grandes historiales
- Simulación de clientes grandes y pequeños mezclados.

### Criterios de éxito o fallo
Éxito:
- Tasa de errores < 1%.
- CPU estable por debajo del 75%.
- Sin crecimiento anormal de memoria.

Fallo:
- Degradación progresiva del rendimiento.
- Timeouts frecuentes.
- Bloqueos en SQL Server.
- Crecimiento constante de consumo de memoria.

## 5. Posibles cuellos de botella y soluciones

### Problemas esperados
- Consultas lentas en `GET /invoice/search` por falta de índices.
- Stored Procedures con scans completos de tabla.
- Bloqueos por inserciones concurrentes.
- Serialización excesiva de respuestas grandes.
- Uso ineficiente de conexiones a SQL Server.
### Soluciones propuestas

- **Índices adecuados**:
    - Índice no clusterizado por `ClientName`.
    - Índices compuestos si aplica (ClientName + Fecha).
- **Optimización de Stored Procedures**:
    - Traer solo las columnas necesarias, no toda la tabla.
    - Paginación en búsquedas por cliente.
- **Caching**:
    - Cachear consultas frecuentes (por ejemplo, facturas consultadas recientemente).

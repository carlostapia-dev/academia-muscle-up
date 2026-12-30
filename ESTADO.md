# Estado del proyecto

Última actualización: 2026-12-30

## Hecho

- Sitio publicado en Vercel desde `main`.
- Registro por correo, cuestionario de 5 preguntas y guardado de progreso en Supabase.
- Cuatro migraciones aplicadas en Supabase.
- Pipeline que compila la aplicación y revisa la sintaxis de JavaScript y de las funciones.
- Agente semanal del blog programado para los domingos a las 20:00 (Chile), con aprobación en Slack.

## En curso

- Contexto compartido del proyecto: `CLAUDE.md` y `ESTADO.md`.

## Siguiente

1. Exigir PR y pipeline aprobado para integrar a `main`.
2. Probar a mano el agente del blog antes del domingo 3 de enero de 2027.
3. Primeras pruebas automáticas: unitarias y de punta a punta en registro, cuestionario y progreso.
4. Despliegue de prueba por cada PR, con una base de datos separada de producción.
5. Revisión general de seguridad de la base de datos.
6. Migrar de .NET 8 (sin soporte desde el 10-11-2026) a .NET 10.
7. Monitoreo de errores en producción.
8. Indicadores y dashboard en Power BI con datos autorizados.

## Decisiones

- 2026-12-30: GitHub Flow. `main` es la única rama permanente; desarrollo, QA y producción son ambientes, no ramas.
- 2026-12-30: PostgreSQL con Supabase; no se usa MySQL.
- 2026-12-30: Claude hace los cambios y Carlos valida y aprueba.

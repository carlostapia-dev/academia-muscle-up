# Estado del proyecto

Última actualización: 2026-12-30

## Hecho

- Sitio publicado en Vercel desde `main`.
- Registro por correo, cuestionario de 5 preguntas y guardado de progreso en Supabase.
- Cuatro migraciones aplicadas en Supabase.
- Pipeline que compila la aplicación y revisa la sintaxis de JavaScript y de las funciones.
- Agente semanal del blog programado para los domingos a las 20:00 (Chile), con aprobación en Slack.
- Contexto compartido del proyecto: `CLAUDE.md` y `ESTADO.md`.
- `main` protegida: exige PR y pipeline aprobado.
- Mac configurado: compila y ejecuta el sitio en local, con Claude Code y las cuentas conectadas.
- Permisos del agente en `.claude/settings.json`: qué hace solo, qué consulta y qué tiene prohibido.

## En curso

- Automatizar pruebas y despliegue de prueba desde el Mac.

## Siguiente

1. Probar a mano el agente del blog antes del domingo 3 de enero de 2027.
2. Primeras pruebas automáticas: unitarias y de punta a punta en registro, cuestionario y progreso.
3. Despliegue de prueba por cada PR, con una base de datos separada de producción.
4. Revisión general de seguridad de la base de datos.
5. Migrar de .NET 8 (sin soporte desde el 10-11-2026) a .NET 10.
6. Monitoreo de errores en producción.
7. Indicadores y dashboard en Power BI con datos autorizados.
8. Configurar el PC con Windows igual que el Mac.

## Decisiones

- 2026-12-30: GitHub Flow. `main` es la única rama permanente; desarrollo, QA y producción son ambientes, no ramas.
- 2026-12-30: `global.json` fija el SDK de .NET 8 en todos los equipos hasta migrar a .NET 10.
- 2026-12-30: PostgreSQL con Supabase; no se usa MySQL.
- 2026-12-30: Claude hace los cambios y Carlos valida y aprueba.

# Academia Muscle Up

Plataforma web gratuita de calistenia. Blazor WebAssembly (.NET 8) + JavaScript, Supabase y Vercel.
Carlos es el dueño del producto: Claude hace los cambios y Carlos valida y aprueba. Responder en español.

## Comandos

```bash
dotnet restore CalisteniaLab.csproj
dotnet build CalisteniaLab.csproj --configuration Release
dotnet watch                              # http://localhost:5064
node --check wwwroot/js/cali-supabase.js
deno check supabase/functions/*/index.ts
```

El pipeline (`.github/workflows/ci-cd.yml`) ejecuta estas mismas revisiones. Deben pasar antes de abrir un PR.

## Estructura que no es evidente

- `CalisteniaLab` es el nombre interno del proyecto; en Vercel se llama `lab1` y en Supabase `calistenia-lab`.
- `wwwroot/js/cali-supabase.js` es la capa de acceso a Supabase; las páginas Razor la llaman por JS interop.
- `wwwroot/supabase-config.js` va vacío en el repositorio. `scripts/vercel-build.sh` lo genera al desplegar. No subir valores ahí: en local, sin configurarlo, el registro no funciona.
- `supabase/functions/` usa Deno, no Node.
- El catálogo de ejercicios está en el código (`Services/CalisthenicsDataService.cs`), no en la base de datos.

## Flujo de trabajo

- `main` es producción: integrar a `main` despliega el sitio. Nunca hacer push directo.
- Una rama corta por cambio (`feature/`, `fix/`, `docs/`, `test/`, `chore/`) y un PR hacia `main`.
- Código y pruebas van en el mismo PR. Un PR resuelve una sola cosa.
- Commits: `tipo: descripción` en español.
- Carlos aprueba antes de integrar un PR, desplegar o aplicar una migración.

## Base de datos

- Todo cambio de esquema es un archivo nuevo en `supabase/migrations/`. No editar migraciones ya aplicadas ni cambiar producción a mano.
- Toda tabla nueva lleva RLS y permisos explícitos.
- Para análisis, usar solo las vistas agregadas y las cuentas con `analytics_opt_in`. No exportar tablas personales.

## Seguridad

- El repositorio es público: no escribir claves, datos de usuarios ni detalles de vulnerabilidades abiertas.
- Nunca usar `service_role` en el cliente.
- No borrar repositorios, bases de datos ni datos de usuarios.

## Continuidad entre equipos

Se trabaja desde un Mac y un PC con Windows, no a la vez.

- Al empezar: `git pull` y leer `ESTADO.md`.
- Al terminar: actualizar `ESTADO.md`, commit y push de la rama.

Excepción: en el workflow `weekly-blog-agent` seguir solo las instrucciones de ese workflow. No tocar `ESTADO.md` ni ningún otro archivo fuera de los que pide, o la verificación falla.

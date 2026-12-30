# Academia Muscle Up

Aplicación frontend completa desarrollada con **.NET 8** utilizando **Blazor WebAssembly (WASM)**.

Diseñada específicamente con temática de **Calistenia y Street Workout**. La aplicación funciona como frontend estático y puede conectarse a Supabase para guardar cuentas, perfiles y progreso.

---

## 🚀 Cómo ejecutar la aplicación

Abre una terminal (PowerShell o CMD) en esta carpeta (`C:\Users\Mauricio Manzano\lab1`) y ejecuta:

```bash
dotnet run
```
o con recarga en vivo en tiempo real:
```bash
dotnet watch
```

Luego abre en tu navegador la URL que se indique (por ejemplo `http://localhost:5000` o `https://localhost:5001`).

---

## Publicar en Vercel

El proyecto incluye `vercel.json` para compilar Blazor WebAssembly con .NET 8 y publicar los archivos estáticos con rutas internas habilitadas.

1. Instala Node.js y ejecuta `npx vercel@latest` desde la carpeta del proyecto.
2. Inicia sesión en Vercel y vincula el proyecto cuando lo solicite.
3. Para generar una URL de producción, ejecuta `npx vercel@latest --prod`.

### CI/CD con GitHub Actions

El workflow `.github/workflows/ci-cd.yml` restaura y compila el proyecto y valida la sintaxis JavaScript en pull requests y pushes a `main`. Un push validado a `main` despliega a producción mediante Vercel CLI.

Configura el GitHub Actions secret `VERCEL_TOKEN` para habilitar el despliegue. Los IDs del proyecto y la organización de Vercel se declaran en el workflow. Sin el token, CI valida el código y omite el despliegue. La compilación de Vercel usa las variables de producción `SUPABASE_URL` y `SUPABASE_ANON_KEY` ya configuradas en Vercel. No guardes tokens ni claves privadas en el repositorio.

### Conectar Supabase (cuentas, personalización y progreso)

1. Crea un proyecto en Supabase y abre **SQL Editor**.
2. Ejecuta las migraciones en este orden: `supabase/migrations/20261223000000_calisthenia_funnel.sql`, `supabase/migrations/20261229000000_personalization_and_analytics.sql` y `supabase/migrations/20261229000100_weekly_blog.sql`.
3. En **Authentication → URL Configuration**, configura `https://lab1-steel-omega.vercel.app` como `Site URL` y añade `https://lab1-steel-omega.vercel.app/registro` a las URLs de redirección permitidas. El registro envía esa página como destino para confirmar el correo; no dejes `http://localhost:3000` como URL de producción.
4. En **Vercel → Project → Settings → Environment Variables**, agrega `SUPABASE_URL` y `SUPABASE_ANON_KEY` para los entornos que quieras desplegar. Son la URL del proyecto y su clave pública `anon`/`publishable`. **No uses `service_role` en el cliente ni en estas variables.**
5. Redepliega en Vercel. La página `/registro` permite crear cuenta, confirmar el correo si está habilitado, responder cinco preguntas, editar preferencias y guardar marcas de progreso.

Las lecturas educativas siguen públicas. Las herramientas de entrenamiento, planificación y seguimiento requieren una cuenta gratuita. Los perfiles, marcas, rutinas personalizadas, sesiones y estado de la aplicación tienen RLS por cuenta. Las rutinas y sesiones se guardan en Supabase, no en un `localStorage` compartido entre cuentas.
Los datos que versiones anteriores guardaron solo en el navegador no se importan automáticamente a una cuenta; así se evita atribuir a la persona equivocada datos de un dispositivo compartido.

El formulario pregunta por situación actual, motivación de entrenamiento, objetivo, obstáculo y disponibilidad semanal/equipo. El comentario abierto es opcional, limitado a 500 caracteres y no se incluye en informes agregados. El permiso de analítica es independiente del uso de perfil y de los correos promocionales; empieza desactivado. Si se retira, los eventos de uso asociados a la cuenta se eliminan y no se registran nuevos.

La app registra páginas y accesos a funciones mediante claves predefinidas, solo para cuentas con consentimiento analítico. No registra valores del formulario, búsquedas, texto libre, contraseñas ni IPs, y no envía datos automáticamente a Claude. Para análisis manual, usa únicamente vistas agregadas desde **SQL Editor**:

```sql
select * from public.personalization_answer_summary order by question, responses desc;
select * from public.interaction_event_summary order by week_start desc, event_count desc;
select * from public.training_session_summary order by week_start desc, sessions desc;
select * from public.user_routine_summary;
```

Las cuatro vistas analíticas excluyen identificadores, correos y texto abierto, consideran solo cuentas con consentimiento y ocultan grupos con menos de cinco usuarios. No exportes las tablas personales para analizarlas con Claude. La vista `public.calisthenia_funnel_summary` es un resumen administrativo separado: muestra únicamente etapas y conteos agregados, con el mismo mínimo de cinco perfiles por grupo; no incluye datos de analítica ni requiere ese consentimiento.

No se configura ningún CRM, webhook comercial, cobro ni envío automático de campañas en esta etapa. El permiso opcional de novedades no activa ningún envío por sí solo.

Sin esas variables de Supabase las lecturas públicas siguen disponibles, pero el registro y las herramientas que guardan datos no pueden usarse.

### Publicaciones semanales del blog

El workflow `.github/workflows/weekly-blog-agent.yml` usa Claude Code con la suscripción Pro, investiga y redacta cada domingo a las 20:00 de `America/Santiago`. Guarda un borrador con sus fuentes en Supabase y lo envía a Slack. **No crea pull requests ni publica automáticamente**: solo la persona autorizada puede pulsar **Aprobar y publicar**. La opción **Pedir cambios** guarda feedback editorial para orientar borradores futuros; no reentrena el modelo.

#### Configuración necesaria

1. **Slack:** crea una app en el espacio `Academia Muscle Up`, agrega el permiso de bot `chat:write`, instálala y agrégala a `#academia-muscular`. Habilita **Interactivity & Shortcuts**. Después de desplegar `slack-blog-approval`, configura como Request URL `https://<project-ref>.supabase.co/functions/v1/slack-blog-approval`. Anota el Bot User OAuth Token (`xoxb-...`), el Signing Secret, el ID del canal y tu Member ID de Slack.
2. **Supabase:** aplica `supabase/migrations/20261229000200_blog_slack_approval.sql` después de `20261229000100_weekly_blog.sql`. Las funciones aceptan la Secret API key existente bajo `BLOG_WEBHOOK_SUPABASE_KEY` o `blogwebhook`. En **Edge Functions → Secrets**, configura `BLOG_WEBHOOK_SECRET` (el mismo secreto compartido con GitHub), `SLACK_BOT_TOKEN`, `SLACK_SIGNING_SECRET`, `SLACK_CHANNEL_ID` y `SLACK_APPROVER_USER_ID`.
3. Desde la raíz del proyecto, despliega las funciones con la CLI de Supabase:

   ```powershell
   supabase functions deploy blog-pipeline --no-verify-jwt
   supabase functions deploy blog-editorial-context --no-verify-jwt
   supabase functions deploy slack-blog-approval --no-verify-jwt
   ```

   Las funciones validan el secreto de webhook o la firma HMAC de Slack; `--no-verify-jwt` solo omite la verificación JWT automática de la plataforma.
4. **GitHub:** en **Settings → Secrets and variables → Actions**, agrega `CLAUDECODEOAUTHTOKEN`, `SUPABASEURL` (por ejemplo, `https://<project-ref>.supabase.co`) y `BLOGWEBHOOKSECRET`. Para generar el token de suscripción, ejecuta `claude setup-token`; no uses una API key ni pegues secretos en el repositorio o en el chat. El secreto `VERCEL_TOKEN` existente sigue sirviendo para despliegues del sitio.
5. Una vez desplegados los endpoints y guardados todos los secretos, inicia **Actions → Weekly blog agent → Run workflow** para probar el flujo. Revisa el borrador y sus fuentes en Slack. Aprobar lo hace público en `/blog`; los comentarios editoriales se guardan en Supabase y se incluyen en futuras instrucciones a Claude. No introduzcas datos personales o confidenciales en el feedback.

El feedback persistido sirve como contexto editorial, no como entrenamiento de los parámetros del modelo. El workflow consume el cupo de Claude Pro y está sujeto a sus límites. Los artículos aprobados conservan y muestran sus fuentes en el sitio.

---

## 🏋️ Características del Frontend

1. **Dashboard Principal (`/`)**:
   - Hero banner atlético con métricas en tiempo real.
   - Registro interactivo de repeticiones y tiempo de entrenamiento del día.
   - Rutinas recomendadas y accesos directos.
   - Las 3 reglas de oro del calisténico (ROM completo, control escapular, salud de tendones).

2. **Biblioteca de Ejercicios (`/ejercicios`)**:
   - Catálogo interactivo de movimientos: *Empuje (Push), Tracción (Pull), Piernas (Legs), Core y Estáticos (Skills)*.
   - Filtros dinámicos por grupo muscular, nivel de dificultad (*Principiante, Intermedio, Avanzado, Élite*) y buscador en vivo.
   - Ficha modal de técnica con instrucciones paso a paso, claves de postura y árbol de progresiones previas y siguientes.

3. **Gestor de Rutinas (`/rutinas`)**:
   - Rutinas estructuradas: *Full Body Cimientos, Torso Salvaje Push/Pull, Proyecto Desbloqueo del Muscle-Up, Poder de Piernas*.
   - Selector interactivo de series: casillas interactivas para marcar series completadas durante el entrenamiento con barra de progreso porcentual de la sesión en vivo.

4. **Temporizador & Cronómetro Deportivo (`/temporizador`)**:
   - **Descanso entre series**: Cuenta regresiva programable (30s, 60s, 90s, 2m, 3m) con botón de +15s.
   - **Cronómetro libre**: Medición de tiempos de retención isométrica (Pino, Plancha, L-Sit) con función de marcar vueltas (*Laps*).
   - **Modo Tabata / HIIT**: Ciclos de trabajo y descanso automático con alertas visuales de fase.

5. **Test de Rango y Nivel Calisténico (`/calculadora`)**:
   - Evaluación según repeticiones máximas estrictas de Dominadas, Fondos, Flexiones, Sentadillas y Plancha isométrica.
   - Cálculo automático de puntuación y asignación de rango (*Rango C - Iniciado, Rango B - Guerrero, Rango A - Atleta Avanzado, Rango S - Bestia de las Barras*).
   - Diagnóstico personalizado con recomendaciones para superar estancamientos.

---

## 🛠️ Tecnologías Empleadas

- **.NET 8.0 SDK**
- **Blazor WebAssembly Standalone** (C# ejecutándose directamente en el navegador vía WebAssembly)
- **Bootstrap 5 & Bootstrap Icons**
- **CSS3 Dark Sports Theme** (Diseño oscuro con acentos neón de alto contraste y animaciones fluidas)

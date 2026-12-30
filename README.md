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

Las publicaciones nuevas llegan como borradores; no se publican sin aprobación. Para activar el webhook:

1. Despliega la migración `20261229000100_weekly_blog.sql` después de las otras dos.
2. En Supabase, configura el secreto `BLOG_WEBHOOK_SECRET` en **Edge Functions → Secrets** con un valor aleatorio largo. No lo compartas ni lo pongas en la app web.
3. En **Settings → API Keys**, crea una **Secret API key** dedicada al webhook. Configúrala en **Edge Functions → Secrets** como `BLOG_WEBHOOK_SUPABASE_KEY`. La función usa esa clave para guardar borradores; no uses la clave legacy `service_role`.
4. Desde la raíz del proyecto, vincula Supabase una vez con `supabase link --project-ref <project-ref>` y despliega la función: `supabase functions deploy blog-webhook --no-verify-jwt`. La función valida el secreto `x-blog-webhook-secret`; `--no-verify-jwt` desactiva solo la verificación JWT de la plataforma, no la autenticación propia del webhook.
5. En n8n, configura la zona horaria del workflow como `America/Santiago` y un **Schedule Trigger** para domingo a las 20:00. El flujo puede usar Claude para redactar un artículo original y luego hacer un **HTTP Request** `POST` a `https://<project-ref>.supabase.co/functions/v1/blog-webhook`, con `Content-Type: application/json` y el secreto en `x-blog-webhook-secret`. Guarda el secreto como credencial en n8n. No envíes correos, respuestas individuales ni texto abierto de los usuarios; usa temas editoriales generales.
6. Envía un JSON con `slug`, `title`, `category`, `summary`, `action` y `sections` (2 a 8 objetos con `title` y `content`). La función valida los campos permitidos y guarda el artículo con estado `draft`. Ejemplo:

   ```json
   {
     "slug": "controlar-el-rir-en-calistenia",
     "title": "Usar el RIR para regular el esfuerzo",
     "category": "Metodología",
     "summary": "Una guía práctica para estimar repeticiones en reserva sin convertir cada serie en una prueba máxima.",
     "action": "Prueba el método en un ejercicio conocido y registra repeticiones limpias y esfuerzo percibido.",
     "sections": [
       {
         "title": "Qué estima el RIR",
         "content": "El RIR es una estimación personal de cuántas repeticiones técnicamente válidas podrías hacer al terminar una serie."
       },
       {
         "title": "Cómo empezar",
         "content": "Usa un movimiento que conozcas, termina con margen y compara tus registros con el mismo estándar de técnica."
       }
     ]
   }
   ```
6. Revisa los borradores en **Supabase → Table Editor → blog_articles**. Para aprobar uno, cambia `status` a `published`; la fecha se completa automáticamente. También puedes hacerlo en SQL Editor:

   ```sql
   select slug, title, created_at
   from public.blog_articles
   where status = 'draft'
   order by created_at desc;

   update public.blog_articles
   set status = 'published'
   where slug = 'slug-aprobado' and status = 'draft';
   ```

Los artículos aprobados aparecen en `/blog` y se pueden abrir por su slug. Las publicaciones existentes siguen disponibles como archivo. No se publica automáticamente: el horario genera un borrador y tú decides cuándo aprobarlo.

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

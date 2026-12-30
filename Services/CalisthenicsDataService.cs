using CalisteniaLab.Models;

namespace CalisteniaLab.Services;

public class CalisthenicsDataService
{
    private readonly List<Exercise> _exercises = new()
    {
        // ==================== ESTÁTICOS / ISOMÉTRICOS ====================
        new Exercise
        {
            Id = "iso-1",
            Name = "Full Planche",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Deltoides anterior, Bíceps (tendón distal), Serrato anterior",
            SecondaryMuscles = "Pectoral mayor, Core completo, Lumbares, Glúteos",
            Description = "El pináculo del empuje estático: cuerpo horizontal paralelo al suelo apoyado solo sobre las manos.",
            Icon = "🦅",
            Instructions = new()
            {
                "Coloca manos al ancho de hombros con dedos extendidos y ligera rotación externa.",
                "Realiza una protracción escapular máxima (empujar el suelo separando omóplatos).",
                "Inclina los hombros por delante de las muñecas manteniendo los codos bloqueados como barras de acero.",
                "Eleva las piernas juntas en el aire hasta quedar exactamente horizontal de cabeza a pies."
            },
            Tips = new()
            {
                "Jamás flexiones los codos ni siquiera 1 grado; la fuerza se transmite a los tendones del bíceps.",
                "Aprieta glúteos y cuádriceps al máximo para evitar que las piernas caigan."
            },
            ProgressionPrevious = "Straddle Planche (8-10 seg)",
            ProgressionNext = "Full Planche Push-ups"
        },
        new Exercise
        {
            Id = "iso-2",
            Name = "Straddle Planche",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides anterior, Tendón del bíceps, Serratos",
            SecondaryMuscles = "Core, Glúteo medio, Lumbares",
            Description = "Variación de plancha con piernas abiertas en V que reduce el brazo de palanca un 25-30%.",
            Icon = "⚡",
            Instructions = new()
            {
                "Adopta posición de flexión inclinada en el suelo o paralelas.",
                "Abre las piernas ampliamente hacia los lados.",
                "Empuja con fuerza hacia el suelo y desplaza el centro de masas hacia adelante.",
                "Eleva las caderas y piernas hasta la altura de los hombros."
            },
            Tips = new()
            {
                "Cuanto más amplia sea la apertura de piernas (straddle), menor será el torque articular sobre los hombros.",
                "Mantén retroversión pélvica activa."
            },
            ProgressionPrevious = "Advanced Tuck Planche",
            ProgressionNext = "Full Planche"
        },
        new Exercise
        {
            Id = "iso-3",
            Name = "Tuck Planche",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Deltoides anterior, Serrato anterior, Tríceps",
            SecondaryMuscles = "Core, Flexores de cadera, Muñecas",
            Description = "Primera postura isométrica de plancha con las rodillas recogidas sobre el pecho.",
            Icon = "📦",
            Instructions = new()
            {
                "Apoya las manos en el suelo o paralelas pequeñas.",
                "Protracciona los omóplatos fuertemente y adelanta los hombros.",
                "Recoge las rodillas pegadas al esternón y despega los pies del suelo.",
                "Mantén los brazos 100% rectos y la espalda redondeada."
            },
            Tips = new()
            {
                "No permitas que las caderas se hundan por debajo de los hombros.",
                "Acondiciona las muñecas previamente con giros y balanceos."
            },
            ProgressionPrevious = "Planche Leans y Pseudo Planche Push-ups",
            ProgressionNext = "Advanced Tuck Planche"
        },
        new Exercise
        {
            Id = "iso-4",
            Name = "Advanced Tuck Planche",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides anterior, Bíceps, Core, Lumbares",
            SecondaryMuscles = "Serratos, Glúteos",
            Description = "Paso intermedio crucial: abrir el ángulo torso-muslo a 90° con la espalda totalmente plana.",
            Icon = "📐",
            Instructions = new()
            {
                "Desde posición de Tuck, empuja las rodillas hacia atrás hasta formar un ángulo de 90° con la cadera.",
                "Aplana la zona lumbar eliminando la joroba pronunciada.",
                "Mantén la línea horizontal de los hombros hasta la pelvis."
            },
            Tips = new()
            {
                "La carga en los hombros aumenta exponencialmente en comparación con el Tuck normal.",
                "Entrena aguantadas de 8 a 12 segundos con RIR 1-2."
            },
            ProgressionPrevious = "Tuck Planche (20 segundos limpios)",
            ProgressionNext = "Straddle Planche"
        },
        new Exercise
        {
            Id = "iso-5",
            Name = "Maltese (Plancha Maltesa)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Pectoral mayor (porción clavicular), Bíceps braquial, Deltoides anterior",
            SecondaryMuscles = "Core profundo, Serratos, Antebrazos",
            Description = "Plancha gimnástica extrema con los brazos abiertos ampliamente hacia los costados a nivel pectoral.",
            Icon = "⚔️",
            Instructions = new()
            {
                "Ubícate en anillas o en suelo con agarre amplio.",
                "Abre los brazos en cruz lateral manteniendo codos totalmente extendidos.",
                "Baja el cuerpo hasta que quede horizontal al nivel de los brazos.",
                "Aplica fuerza de cierre pectoral isométrica brutal."
            },
            Tips = new()
            {
                "Requiere años de preparación del tendón distal del bíceps.",
                "Entrena siempre con bandas elásticas en cadera para regular la carga neuromuscular."
            },
            ProgressionPrevious = "Straddle Planche + Banded Maltese Holds",
            ProgressionNext = "Maltese en Anillas sin asistencia"
        },
        new Exercise
        {
            Id = "iso-6",
            Name = "Front Lever (Palanca Frontal)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal ancho, Redondo mayor, Pectoral menor",
            SecondaryMuscles = "Core completo, Isquiosurales, Glúteos, Antebrazos",
            Description = "Cuerpo suspendido en el aire horizontalmente paralelo al suelo colgado de la barra.",
            Icon = "📏",
            Instructions = new()
            {
                "Cuelga de la barra con agarre prono al ancho de hombros.",
                "Deprime fuertemente los hombros (lejos de las orejas) y activa dorsales con brazos rectos.",
                "Eleva el cuerpo hasta que quede recto como una tabla horizontal.",
                "Mantén la cabeza neutra mirando hacia el techo o tus pies."
            },
            Tips = new()
            {
                "Imagina que quieres empujar la barra hacia abajo en dirección a tus caderas.",
                "No flexiones los codos para compensar fatiga dorsal."
            },
            ProgressionPrevious = "Advanced Tuck Front Lever (12s)",
            ProgressionNext = "Front Lever Pull-ups"
        },
        new Exercise
        {
            Id = "iso-7",
            Name = "Back Lever (Palanca Trasera)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Dorsal ancho, Bíceps (en extensión), Deltoides posterior",
            SecondaryMuscles = "Lumbares, Glúteos, Pectoral",
            Description = "Cuerpo horizontal suspendido boca abajo colgado de la barra o anillas.",
            Icon = "🔄",
            Instructions = new()
            {
                "Pasa las piernas a través de los brazos (Skin the cat).",
                "Desciende el cuerpo hasta la posición horizontal mirando hacia el suelo.",
                "Bloquea codos y aprieta glúteos y piernas en línea recta."
            },
            Tips = new()
            {
                "Aprende primero con agarre neutro o prono para reducir torsión en el bíceps.",
                "Domina el German Hang durante al menos 40 segundos antes de intentar el Back Lever completo."
            },
            ProgressionPrevious = "Straddle Back Lever y German Hang",
            ProgressionNext = "Back Lever Pull-outs a una mano"
        },
        new Exercise
        {
            Id = "iso-8",
            Name = "Human Flag (Bandera Humana)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Oblicuos, Dorsal ancho, Deltoides, Serratos",
            SecondaryMuscles = "Abductores, Glúteo medio, Antebrazos",
            Description = "Cuerpo completamente extendido en el aire perpendicular a una barra vertical.",
            Icon = "🚩",
            Instructions = new()
            {
                "Agarra una barra vertical con la mano inferior empujando y la mano superior traccionando.",
                "Bloquea ambos brazos como columnas rígidas.",
                "Patea y eleva el tronco y piernas hasta quedar paralelo al suelo.",
                "Contrae oblicuos laterales para sostener la línea horizontal."
            },
            Tips = new()
            {
                "El brazo inferior es el puntal de empuje y el superior es el ancla de tracción.",
                "Empieza con variaciones con piernas recogidas (Tuck Flag) o piernas abiertas (Straddle Flag)."
            },
            ProgressionPrevious = "Straddle Human Flag y Levantamientos laterales de cadera",
            ProgressionNext = "Human Flag Pull-ups"
        },
        new Exercise
        {
            Id = "iso-9",
            Name = "Iron Cross (Cruz de Hierro en Anillas)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Dorsal ancho, Pectoral mayor, Bíceps distal, Redondo mayor",
            SecondaryMuscles = "Deltoides, Core, Antebrazos",
            Description = "Sostenerse en anillas con los brazos abiertos en línea recta horizontal a 90° respecto al torso.",
            Icon = "✝️",
            Instructions = new()
            {
                "Inicia en soporte de anillas con brazos bloqueados.",
                "Abre los brazos controladamente hacia los lados manteniendo el falso agarre.",
                "Detén el descenso cuando las manos y hombros formen una sola línea recta horizontal.",
                "Sostén la tensión isométrica respirando de forma controlada."
            },
            Tips = new()
            {
                "Movimiento insignia de la gimnasia olímpica con cargas gigantescas en los tendones del codo.",
                "Requiere meses de preparación con bandas elásticas y cruces asistidas con polea."
            },
            ProgressionPrevious = "Fondos RTO profundos + Cross asistido con banda",
            ProgressionNext = "Iron Cross to Maltese"
        },
        new Exercise
        {
            Id = "iso-10",
            Name = "L-Sit en Paralelas / Suelo",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Recto abdominal, Psoas ilíaco, Tríceps, Serrato anterior",
            SecondaryMuscles = "Cuádriceps, Antebrazos, Pectoral menor",
            Description = "Sostener el cuerpo con brazos rectos y piernas extendidas a 90° formando una L perfecta.",
            Icon = "🪑",
            Instructions = new()
            {
                "Apoya las palmas en barras paralelas o en el suelo.",
                "Deprime con fuerza los hombros hacia abajo (lejos de las orejas).",
                "Eleva las piernas totalmente estiradas paralelas al suelo.",
                "Apunta los dedos de los pies hacia el frente y aprieta cuádriceps."
            },
            Tips = new()
            {
                "En el suelo requiere mayor compresión abdominal y depresión escapular que en paralelas.",
                "Si caen las piernas, falta fuerza en el psoas ilíaco y cuádriceps."
            },
            ProgressionPrevious = "Tuck L-Sit (rodillas al pecho)",
            ProgressionNext = "V-Sit y Manna"
        },
        new Exercise
        {
            Id = "iso-11",
            Name = "V-Sit & Manna",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Tríceps, Deltoides posterior, Recto abdominal, Psoas",
            SecondaryMuscles = "Cuádriceps, Lumbares, Isquiotibiales (flexibilidad activa)",
            Description = "Elevar las piernas por encima de la horizontal hacia la vertical con caderas empujadas hacia adelante.",
            Icon = "⚡",
            Instructions = new()
            {
                "Desde posición de L-Sit en suelo o paralelas, empuja las caderas hacia adelante.",
                "Eleva las piernas rectas apuntando hacia arriba formando una V cerrada.",
                "En el Manna, el torso y las piernas quedan paralelos al suelo por encima de los brazos."
            },
            Tips = new()
            {
                "Demanda una flexibilidad activa isquiotibial y fuerza de tríceps fuera de lo común.",
                "Progresa incrementando el ángulo del L-Sit grado a grado."
            },
            ProgressionPrevious = "L-Sit consolidado de 25 segundos",
            ProgressionNext = "Manna completo"
        },
        new Exercise
        {
            Id = "iso-12",
            Name = "Hollow Body Hold",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Recto abdominal, Transverso del abdomen",
            SecondaryMuscles = "Psoas, Cuádriceps",
            Description = "La postura base de tensión corporal y retroversión pélvica indispensable para calistenia.",
            Icon = "🍌",
            Instructions = new()
            {
                "Acuéstate boca arriba y pega firmemente la zona lumbar al suelo.",
                "Extiende los brazos por detrás de la cabeza y las piernas al frente.",
                "Eleva hombros y piernas unos 10-15 cm del piso formando un barco curvo.",
                "Mantén la contracción isométrica sin despegar la zona lumbar."
            },
            Tips = new()
            {
                "Si la espalda se arquea, flexiona las rodillas hasta ganar fuerza central.",
                "Imprescindible para no arquear la columna en pino y plancha."
            },
            ProgressionPrevious = "Plancha abdominal frontal",
            ProgressionNext = "Dragon Flag"
        },
        new Exercise
        {
            Id = "iso-13",
            Name = "Dead Hang Activo en Barra",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Antebrazos (agarre), Dorsal ancho, Trapecio inferior",
            SecondaryMuscles = "Manguito rotador, Serrato anterior",
            Description = "Suspensión en barra con escápulas deprimidas y activas para fuerza de agarre y salud de hombros.",
            Icon = "🧗",
            Instructions = new()
            {
                "Cuelga de la barra fija con agarre prono a la anchura de hombros.",
                "Tira de las escápulas hacia abajo separando los hombros de las orejas (agarre activo).",
                "Aprieta el abdomen y glúteos evitando balanceos.",
                "Aguanta la posición de 45 a 60 segundos."
            },
            Tips = new()
            {
                "Alterna con dead hang pasivo para descomprimir la columna vertebral.",
                "Base obligatoria antes de intentar dominadas estrictas."
            },
            ProgressionPrevious = "Suspensión con pies apoyados",
            ProgressionNext = "One Arm Dead Hang (a un brazo)"
        },
        new Exercise
        {
            Id = "iso-14",
            Name = "Ring Support Hold (RTO)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Deltoides anterior, Pectoral, Tríceps, Serratos",
            SecondaryMuscles = "Manguito rotador, Core, Muñecas",
            Description = "Soporte sobre anillas con codos bloqueados y palmas giradas 45° hacia el frente (Rings Turned Out).",
            Icon = "⭕",
            Instructions = new()
            {
                "Súbete a las anillas a brazos estirados.",
                "Deprime los hombros hacia abajo con fuerza.",
                "Gira las anillas hacia afuera mostrando el interior de los codos hacia adelante (RTO).",
                "Sostén la postura sin tambalearte durante 20 a 30 segundos."
            },
            Tips = new()
            {
                "La rotación externa (RTO) activa los estabilizadores profundos del hombro.",
                "No permitas que las anillas toquen los muslos ni el torso."
            },
            ProgressionPrevious = "Soporte en anillas neutral (anillas paralelas)",
            ProgressionNext = "RTO Dips y Ring Muscle-Up"
        },

        // ==================== MOVIMIENTOS DINÁMICOS: EMPUJE ====================
        new Exercise
        {
            Id = "push-1",
            Name = "Flexiones Estándar (Push-ups)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Pectoral mayor, Tríceps braquial, Deltoides anterior",
            SecondaryMuscles = "Core, Serrato anterior",
            Description = "Empuje horizontal básico con peso corporal para construir fuerza en el tren superior.",
            Icon = "💪",
            Instructions = new()
            {
                "Posición de plancha alta con manos al ancho de hombros.",
                "Baja el pecho de forma controlada hasta rozar el suelo.",
                "Codos a 45 grados respecto al cuerpo.",
                "Empuja de vuelta extendiendo brazos sin colapsar el abdomen."
            },
            Tips = new() { "Rango de movimiento completo en cada rep.", "Retroversión pélvica activa." },
            ProgressionPrevious = "Flexiones inclinadas con manos elevadas",
            ProgressionNext = "Flexiones Diamante y Pseudo Planche Push-ups"
        },
        new Exercise
        {
            Id = "push-2",
            Name = "Flexiones Diamante",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Tríceps braquial, Pectoral interno, Deltoides anterior",
            SecondaryMuscles = "Core",
            Description = "Variación cerrada con índices y pulgares juntos que traslada la carga a los tríceps.",
            Icon = "💎",
            Instructions = new()
            {
                "Une pulgares e índices bajo el esternón.",
                "Desciende rozando los codos con las costillas.",
                "Empuja fuerte hasta extender brazos."
            },
            Tips = new() { "Si hay molestia en muñecas, separa un poco las palmas." },
            ProgressionPrevious = "Flexiones estándar",
            ProgressionNext = "Fondos en paralelas (Dips)"
        },
        new Exercise
        {
            Id = "push-3",
            Name = "Pseudo Planche Push-ups (PPPU)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides anterior, Bíceps distal, Pectoral superior",
            SecondaryMuscles = "Serrato anterior, Core, Muñecas",
            Description = "Flexiones con máxima inclinación hacia adelante simulando la palanca de la plancha.",
            Icon = "📐",
            Instructions = new()
            {
                "Manos a la altura de la cintura o abdomen con dedos hacia afuera.",
                "Inclina los hombros 20-30 cm por delante de las muñecas.",
                "Baja manteniendo la protracción escapular y empuja arriba sin perder la inclinación."
            },
            Tips = new() { "Pausa de 1 segundo arriba marcando protracción." },
            ProgressionPrevious = "Flexiones estándar + Planche leans",
            ProgressionNext = "Tuck Planche Push-ups"
        },
        new Exercise
        {
            Id = "push-4",
            Name = "Planche Leans",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Deltoides anterior, Tendón del bíceps, Muñecas",
            SecondaryMuscles = "Core, Serratos",
            Description = "Inclinación isométrica hacia adelante en posición de flexión para fortalecer tendones de hombro.",
            Icon = "📐",
            Instructions = new()
            {
                "Desde plancha alta, camina o inclina los hombros hacia adelante.",
                "Mantén brazos totalmente rectos y escápulas separadas.",
                "Aguanta la postura de 15 a 20 segundos."
            },
            Tips = new() { "Ejercicio indispensable de calentamiento antes de entrenar plancha." },
            ProgressionPrevious = "Plancha alta normal",
            ProgressionNext = "Pseudo Planche Push-ups"
        },
        new Exercise
        {
            Id = "push-5",
            Name = "Pike Push-ups",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Deltoides (hombros), Tríceps, Trapecio",
            SecondaryMuscles = "Core, Serrato",
            Description = "Empuje vertical con cadera elevada preparando la fuerza de flexión en pino.",
            Icon = "🔺",
            Instructions = new()
            {
                "Forma una V invertida con cadera arriba y pies cerca de las manos.",
                "Flexiona codos llevando la coronilla de la cabeza por delante de las manos (triángulo).",
                "Empuja atrás y arriba regresando a la posición inicial."
            },
            Tips = new() { "Eleva los pies en un cajón para incrementar la carga en los hombros." },
            ProgressionPrevious = "Flexiones estándar",
            ProgressionNext = "Wall Handstand Push-up"
        },
        new Exercise
        {
            Id = "push-6",
            Name = "Handstand Push-up contra Pared (Wall HSPU)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides completos, Tríceps, Trapecios",
            SecondaryMuscles = "Core, Lumbar, Muñecas",
            Description = "Flexiones verticales en pino asistidas por la pared con peso corporal completo.",
            Icon = "🧱",
            Instructions = new()
            {
                "Patea a pino con talones en la pared o de cara a la pared.",
                "Baja la cabeza controladamente hasta que roce el piso por delante de las manos.",
                "Empuja con potencia hasta bloquear codos."
            },
            Tips = new() { "Codos a 45 grados; no abrirlos hacia los laterales." },
            ProgressionPrevious = "Pike push-ups con pies elevados",
            ProgressionNext = "Handstand Push-up libre (sin pared)"
        },
        new Exercise
        {
            Id = "push-7",
            Name = "Handstand Push-up Libre (Freestanding HSPU)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Deltoides, Tríceps, Trapecios, Estabilizadores de muñeca",
            SecondaryMuscles = "Core, Glúteos",
            Description = "Flexión y empuje vertical completo en pino libre sin apoyo alguno.",
            Icon = "🤸‍♂️",
            Instructions = new()
            {
                "Sube a pino libre equilibrado.",
                "Desciende en trípode controlando el equilibrio con las yemas de los dedos.",
                "Empuja fuertemente hacia la vertical recuperando la línea recta."
            },
            Tips = new() { "Requiere pino sólido de al menos 45 segundos sin moverse." },
            ProgressionPrevious = "Wall HSPU + Pino libre",
            ProgressionNext = "Deficit HSPU en paralelas"
        },
        new Exercise
        {
            Id = "push-8",
            Name = "Deficit Handstand Push-up",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Deltoides, Tríceps, Pectoral superior",
            SecondaryMuscles = "Trapecio, Core",
            Description = "HSPU realizado sobre paralelas para permitir que los hombros bajen por debajo de las manos.",
            Icon = "🔥",
            Instructions = new()
            {
                "Colócate en pino sobre barras paralelas altas.",
                "Desciende hasta que los hombros toquen las barras (rango profundo).",
                "Empuja con fuerza explosiva de vuelta a la extensión completa."
            },
            Tips = new() { "Máximo rango de movimiento articular en empuje vertical." },
            ProgressionPrevious = "Wall HSPU estricto",
            ProgressionNext = "Deficit HSPU libre"
        },
        new Exercise
        {
            Id = "push-9",
            Name = "Fondos en Paralelas (Dips)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Pectoral inferior, Tríceps, Deltoides anterior",
            SecondaryMuscles = "Core, Trapecio inferior",
            Description = "El rey del empuje vertical en calistenia. Fundamental para el Muscle-Up.",
            Icon = "⚡",
            Instructions = new()
            {
                "Soporte en paralelas con brazos rectos.",
                "Desciende flexionando codos al menos a 90 grados.",
                "Empuja fuertemente contrayendo tríceps y pecho arriba."
            },
            Tips = new() { "Hombros siempre deprimidos, nunca encogidos hacia el cuello." },
            ProgressionPrevious = "Fondos en banco / Flexiones diamante",
            ProgressionNext = "Fondos lastrados y Fondos en anillas RTO"
        },
        new Exercise
        {
            Id = "push-10",
            Name = "Fondos en Barra Recta (Straight Bar Dips)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Pectoral inferior, Tríceps, Deltoides anterior",
            SecondaryMuscles = "Core",
            Description = "Fondos ejecutados sobre una barra fija horizontal por delante del cuerpo.",
            Icon = "➖",
            Instructions = new()
            {
                "Sube sobre la barra recta con brazos bloqueados.",
                "Inclina el torso hacia adelante para sortear la barra.",
                "Baja hasta que el pecho o abdomen toque la barra.",
                "Empuja de vuelta extendiendo brazos."
            },
            Tips = new() { "Movimiento exacto del final del Muscle-Up." },
            ProgressionPrevious = "Fondos en paralelas",
            ProgressionNext = "Muscle-Up estricto"
        },
        new Exercise
        {
            Id = "push-11",
            Name = "Fondos en Anillas RTO (Ring Dips)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Pectoral mayor, Tríceps, Manguito rotador",
            SecondaryMuscles = "Serrato anterior, Core",
            Description = "Fondos en anillas inestables con rotación externa obligatoria al bloquear arriba.",
            Icon = "⭕",
            Instructions = new()
            {
                "Inicia en soporte de anillas con brazos bloqueados.",
                "Baja el pecho por debajo de las manos separando las anillas.",
                "Empuja arriba y al llegar al tope gira las anillas 45° hacia afuera (RTO)."
            },
            Tips = new() { "Desarrolla estabilidad y grosor pectoral inigualable." },
            ProgressionPrevious = "Fondos en paralelas estrictos",
            ProgressionNext = "Fondos en anillas búlgaros"
        },
        new Exercise
        {
            Id = "push-12",
            Name = "Fondos Lastrados en Paralelas (Weighted Dips)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Pectoral, Tríceps, Deltoides",
            SecondaryMuscles = "Core",
            Description = "Fondos ejecutados con cinturón de lastre y discos (+10kg a +60kg) para fuerza hipertrófica máxima.",
            Icon = "🏋️",
            Instructions = new()
            {
                "Ajusta el cinturón de lastre con los discos entre las piernas.",
                "Sube a las paralelas manteniendo la tensión en el core.",
                "Baja a 90° de flexión en el codo y empuja explosivamente hasta extender brazos."
            },
            Tips = new() { "Pilar número 1 del Street Lifting." },
            ProgressionPrevious = "Fondos en paralelas con peso corporal (15 reps)",
            ProgressionNext = "Fondos lastrados con +50% del peso corporal"
        },
        new Exercise
        {
            Id = "push-13",
            Name = "Elevaciones Zanetti con Mancuerna / Goma",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Bíceps distal (tendón), Deltoides anterior, Pectoral",
            SecondaryMuscles = "Antebrazos",
            Description = "Elevación supina con brazos totalmente rectos diseñada por gimnastas para acondicionar tendones.",
            Icon = "🛡️",
            Instructions = new()
            {
                "Acuéstate boca arriba con mancuernas ligeras (1-4 kg) o banda elástica.",
                "Con brazos totalmente rectos y palmas al techo, eleva los brazos desde el suelo hasta 45°.",
                "Desciende de forma lenta y controlada."
            },
            Tips = new() { "No se busca fatiga muscular sino vascularización y grosor del tendón del bíceps." },
            ProgressionPrevious = "Calentamiento articular",
            ProgressionNext = "Planche y Maltese holds"
        },

        // ==================== MOVIMIENTOS DINÁMICOS: TRACCIÓN ====================
        new Exercise
        {
            Id = "pull-1",
            Name = "Dominadas Pronas Estrictas (Pull-ups)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Dorsal ancho, Bíceps braquial, Redondo mayor",
            SecondaryMuscles = "Braquiorradial, Trapecio inferior, Core",
            Description = "El ejercicio fundamental de tracción vertical de la calistenia.",
            Icon = "🧗",
            Instructions = new()
            {
                "Cuelga de la barra con agarre prono un poco más ancho que los hombros.",
                "Deprime escápulas e inicia el tirón vertical estricto.",
                "Lleva la barbilla limpiamente por encima de la barra.",
                "Baja hasta el bloqueo articular completo (dead hang)."
            },
            Tips = new() { "Cero balanceo o kipping; piernas juntas en tensión hollow." },
            ProgressionPrevious = "Dominadas australianas y negativas lentas",
            ProgressionNext = "Dominadas lastradas y Dominadas a una mano"
        },
        new Exercise
        {
            Id = "pull-2",
            Name = "Dominadas Supinas (Chin-ups)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Bíceps braquial, Dorsal ancho",
            SecondaryMuscles = "Pectoral mayor, Braquial anterior",
            Description = "Variación con palmas mirando hacia ti con mayor activación directa del bíceps.",
            Icon = "💪",
            Instructions = new()
            {
                "Agarre con palmas mirando hacia tu rostro al ancho de hombros.",
                "Tracciona concentrándote en flexionar codos y subir el pecho.",
                "Pausa de 1 segundo arriba y descenso controlado."
            },
            Tips = new() { "Excelente para construir base inicial de tracción." },
            ProgressionPrevious = "Remos supinos en barra baja",
            ProgressionNext = "Dominadas pronas estrictas"
        },
        new Exercise
        {
            Id = "pull-3",
            Name = "Dominadas Australianas (Remos)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Dorsal ancho, Romboides, Trapecio medio, Bíceps",
            SecondaryMuscles = "Core, Antebrazos",
            Description = "Tracción horizontal con pies en el suelo ideal para novatos y densidad escapular.",
            Icon = "🚣",
            Instructions = new()
            {
                "Colócate bajo una barra a la altura del pecho o cintura.",
                "Cuerpo recto en diagonal con talones apoyados.",
                "Tira del pecho hacia la barra retrayendo escápulas.",
                "Extiende brazos despacio."
            },
            Tips = new() { "Cuanto más horizontal el cuerpo, más difícil el ejercicio." },
            ProgressionPrevious = "Remos con banda elástica",
            ProgressionNext = "Dominadas pronas completas"
        },
        new Exercise
        {
            Id = "pull-4",
            Name = "Dominadas Explosivas al Esternón",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal ancho, Bíceps, Trapecio, Pectoral",
            SecondaryMuscles = "Core, Agarre",
            Description = "Tracción de máxima aceleración buscando que la barra toque el pecho o el ombligo.",
            Icon = "⚡",
            Instructions = new()
            {
                "Inicia desde dead hang.",
                "Aplica fuerza máxima de tirón tirando de los codos hacia atrás con aceleración.",
                "Sube hasta que la barra llegue al esternón o altura de las costillas."
            },
            Tips = new() { "Requisito clave de potencia para desbloquear el Muscle-Up estricto." },
            ProgressionPrevious = "Dominadas pronas normales (12 reps)",
            ProgressionNext = "Muscle-Up en barra"
        },
        new Exercise
        {
            Id = "pull-5",
            Name = "Dominadas Arqueras (Archer Pull-ups)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal ancho unilateral, Bíceps, Antebrazo",
            SecondaryMuscles = "Core",
            Description = "Tracción asimétrica donde un brazo tira y el otro se extiende horizontalmente a lo largo de la barra.",
            Icon = "🏹",
            Instructions = new()
            {
                "Agarre muy ancho en la barra fija.",
                "Tira hacia un lado llevando la barbilla a esa mano mientras el brazo opuesto se estira recto.",
                "Baja al centro y alterna hacia el otro brazo."
            },
            Tips = new() { "El paso previo más efectivo hacia la dominada a una mano." },
            ProgressionPrevious = "Dominadas pronas estrictas (15 reps)",
            ProgressionNext = "Dominada a una mano (OAPU)"
        },
        new Exercise
        {
            Id = "pull-6",
            Name = "Dominada a Una Mano (One Arm Pull-Up - OAPU)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Dorsal ancho unilateral, Bíceps, Braquial, Antebrazo",
            SecondaryMuscles = "Core, Trapecio, Pectoral",
            Description = "Tracción vertical completa sosteniendo todo el peso corporal con un único brazo.",
            Icon = "🧗‍♂️",
            Instructions = new()
            {
                "Cuelga de un solo brazo con agarre firme supino o prono.",
                "Activa la escápula y tira concentrándote en llevar el codo a la costilla.",
                "Sube hasta que la barbilla supere la barra sin balanceo.",
                "Baja con total control excéntrico."
            },
            Tips = new() { "Fuerza de agarre brutal. Cuidar la inserción del codo contra epitrocleitis." },
            ProgressionPrevious = "Dominadas arqueras + Negativas excéntricas a una mano",
            ProgressionNext = "OAPU con lastre"
        },
        new Exercise
        {
            Id = "pull-7",
            Name = "Dominadas Lastradas (Weighted Pull-ups)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal ancho, Bíceps braquial, Braquiorradial",
            SecondaryMuscles = "Core, Trapecio inferior",
            Description = "Dominadas pronas con sobrecarga externa sujeta a cinturón (+10kg a +50kg) para hipertrofia y fuerza pura.",
            Icon = "🏋️",
            Instructions = new()
            {
                "Coloca el cinturón de lastre con los discos bien fijados.",
                "Cuelga de la barra con codos bloqueados sin oscilación.",
                "Tracciona verticalmente hasta pasar la barbilla holgadamente por encima de la barra.",
                "Desciende a dead hang completo."
            },
            Tips = new() { "La disciplina reina del Street Lifting junto a los fondos lastrados." },
            ProgressionPrevious = "Dominadas estrictas con peso corporal (12 reps)",
            ProgressionNext = "Dominadas con +50% de peso corporal"
        },
        new Exercise
        {
            Id = "pull-8",
            Name = "Muscle-Up en Barra",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal ancho, Tríceps, Pectoral, Bíceps",
            SecondaryMuscles = "Core, Antebrazos",
            Description = "Transición fluida de tracción explosiva a fondo sobre la barra fija.",
            Icon = "👑",
            Instructions = new()
            {
                "Tirón explosivo llevando la barra hacia el abdomen.",
                "Rotación rápida de muñecas y torso por encima de la barra.",
                "Empuja en fondo hasta bloquear los codos."
            },
            Tips = new() { "Evita subir un brazo antes que el otro (subida en pollo / chicken wing)." },
            ProgressionPrevious = "Dominadas explosivas al pecho + Fondos en barra recta",
            ProgressionNext = "Slow Muscle-Up estricto"
        },
        new Exercise
        {
            Id = "pull-9",
            Name = "Muscle-Up en Anillas (Ring Muscle-Up)",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Dorsal, Pectoral, Tríceps, Bíceps",
            SecondaryMuscles = "Core, Muñecas (False grip)",
            Description = "Muscle-up ejecutado en anillas gimnásticas mediante la técnica de falso agarre.",
            Icon = "⭕",
            Instructions = new()
            {
                "Coloca las anillas en falso agarre (apoyando el hueso de la muñeca sobre la anilla).",
                "Tira verticalmente hasta el pecho.",
                "Inclina la cabeza y torso hacia adelante entre las anillas.",
                "Extiende los brazos en fondo de anillas con rotación externa final."
            },
            Tips = new() { "El falso agarre elimina la necesidad de impulso; permite hacerlo 100% estricto y lento." },
            ProgressionPrevious = "Ring Dips + Dominadas en anillas con falso agarre",
            ProgressionNext = "Slow Ring Muscle-Up"
        },
        new Exercise
        {
            Id = "pull-10",
            Name = "Front Lever Pull-ups & Raises",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Dorsal ancho, Redondo mayor, Bíceps, Core",
            SecondaryMuscles = "Pectoral menor, Romboides",
            Description = "Remar o elevar el cuerpo en palanca frontal manteniendo brazos rectos o flexionando codos.",
            Icon = "📏",
            Instructions = new()
            {
                "Desde suspensión en barra, eleva el cuerpo hasta la horizontal con brazos rectos (Raise).",
                "En el pull-up, tracciona desde la horizontal llevando la barra al ombligo."
            },
            Tips = new() { "Uno de los ejercicios más duros de la calistenia mundial." },
            ProgressionPrevious = "Front Lever estático consolidado",
            ProgressionNext = "Front Lever Pull-up a 90°"
        },
        new Exercise
        {
            Id = "pull-11",
            Name = "Skin the Cat en Anillas",
            Category = ExerciseCategory.Traccion,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Deltoides posterior, Dorsal, Bíceps",
            SecondaryMuscles = "Abdomen, Hombros (movilidad)",
            Description = "Pasar el cuerpo a través de los brazos en anillas hasta colgar en German Hang y regresar.",
            Icon = "🐱",
            Instructions = new()
            {
                "Cuelga de las anillas y eleva rodillas pasando los pies entre los brazos.",
                "Desciende controladamente hasta la posición de estiramiento del German Hang.",
                "Tira con dorsales y abdomen para regresar de reversa a la posición inicial."
            },
            Tips = new() { "Desarrolla movilidad y salud de la cápsula del hombro." },
            ProgressionPrevious = "Elevaciones de rodillas en barra",
            ProgressionNext = "Back Lever completo"
        },

        // ==================== MOVIMIENTOS DINÁMICOS: PIERNAS ====================
        new Exercise
        {
            Id = "legs-1",
            Name = "Sentadillas al Aire (Air Squats)",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Cuádriceps, Glúteos, Aductores",
            SecondaryMuscles = "Core, Gemelos",
            Description = "Patrón fundamental de flexión profunda de cadera y rodilla.",
            Icon = "🦵",
            Instructions = new()
            {
                "Pies al ancho de hombros con puntas ligeramente hacia afuera.",
                "Baja la cadera por debajo de las rodillas manteniendo el pecho erguido.",
                "Empuja con toda la planta del pie para ponerte de pie."
            },
            Tips = new() { "No levantes los talones ni dejes que las rodillas colapsen hacia adentro." },
            ProgressionPrevious = "Sentadillas con soporte",
            ProgressionNext = "Sentadilla Búlgara y Pistol Squat"
        },
        new Exercise
        {
            Id = "legs-2",
            Name = "Sentadilla Búlgara",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Cuádriceps, Glúteo mayor, Isquiosurales",
            SecondaryMuscles = "Estabilizadores de cadera y tobillo",
            Description = "Sentadilla unilateral con el empeine trasero elevado sobre un banco.",
            Icon = "🎯",
            Instructions = new()
            {
                "Coloca el pie trasero sobre un banco o soporte elevado.",
                "Da un paso amplio al frente con la pierna de trabajo.",
                "Desciende verticalmente hasta que la rodilla trasera roce el suelo.",
                "Empuja con el talón delantero."
            },
            Tips = new() { "Corrige asimetrías de fuerza entre ambas piernas." },
            ProgressionPrevious = "Zancadas clásicas",
            ProgressionNext = "Pistol Squats"
        },
        new Exercise
        {
            Id = "legs-3",
            Name = "Pistol Squats (Sentadilla Pistola)",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Cuádriceps, Glúteo mayor, Psoas ilíaco",
            SecondaryMuscles = "Tobillo (dorsiflexión), Core",
            Description = "Sentadilla profunda sobre una sola pierna con la otra pierna extendida recta al frente.",
            Icon = "🔫",
            Instructions = new()
            {
                "De pie sobre una pierna, extiende la otra recta hacia el frente.",
                "Flexiona rodilla y cadera bajando de forma controlada.",
                "Toca con el glúteo la pantorrilla sin levantar el talón del piso.",
                "Empuja con potencia para ponerte de pie."
            },
            Tips = new() { "Requiere gran movilidad de tobillo para no caerse hacia atrás." },
            ProgressionPrevious = "Pistol con cajón o asistida con banda",
            ProgressionNext = "Dragon Squat y Shrimp Squat"
        },
        new Exercise
        {
            Id = "legs-4",
            Name = "Dragon Squats",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Glúteo medio, Cuádriceps, Aductores, Tobillo",
            SecondaryMuscles = "Core, Ligamentos de rodilla",
            Description = "Sentadilla a una pierna donde la pierna libre cruza por detrás y por el lateral del cuerpo.",
            Icon = "🐉",
            Instructions = new()
            {
                "Baja en sentadilla sobre una pierna mientras cruzas la pierna libre por detrás de la de apoyo.",
                "Extiende la pierna libre hacia el lado opuesto sin tocar el suelo.",
                "Empuja con fuerza para recuperar la vertical."
            },
            Tips = new() { "Extrema demanda de rotación y estabilidad de cadera y rodilla." },
            ProgressionPrevious = "Pistol Squat consolidada",
            ProgressionNext = "Dragon Squats con salto"
        },
        new Exercise
        {
            Id = "legs-5",
            Name = "Shrimp Squats (Sentadilla Camarón)",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Cuádriceps, Glúteo, Isquiotibiales",
            SecondaryMuscles = "Estabilizadores de tobillo",
            Description = "Sentadilla a una pierna sujetando el tobillo de la pierna contraria doblada por detrás.",
            Icon = "🦐",
            Instructions = new()
            {
                "Flexiona una pierna hacia atrás sujetando el empeine con la mano.",
                "Baja en sentadilla con la pierna de apoyo hasta tocar suavemente el suelo con la rodilla doblada.",
                "Empuja arriba sin balancear el torso."
            },
            Tips = new() { "Mayor activación de cuádriceps en rango acortado que la Pistol." },
            ProgressionPrevious = "Sentadillas búlgaras",
            ProgressionNext = "Pistol y Dragon Squats"
        },
        new Exercise
        {
            Id = "legs-6",
            Name = "Sentadillas con Salto Pliométricas",
            Category = ExerciseCategory.Piernas,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Cuádriceps, Glúteos, Pantorrillas",
            SecondaryMuscles = "Tendón rotuliano, Core",
            Description = "Sentadillas explosivas con salto vertical para potencia elástica del tren inferior.",
            Icon = "💥",
            Instructions = new()
            {
                "Baja a media sentadilla o sentadilla profunda.",
                "Explota hacia arriba despegando los pies del suelo lo más alto posible.",
                "Aterriza suavemente sobre las puntas de los pies amortiguando el impacto."
            },
            Tips = new() { "Aterrizaje silencioso para absorber las fuerzas de impacto con los músculos." },
            ProgressionPrevious = "Sentadillas al aire",
            ProgressionNext = "Saltos a cajón alto"
        },

        // ==================== CORE & ABDOMEN ====================
        new Exercise
        {
            Id = "core-1",
            Name = "Hanging Leg Raises (Toes to Bar)",
            Category = ExerciseCategory.Core,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Recto abdominal inferior, Psoas ilíaco, Oblicuos",
            SecondaryMuscles = "Dorsal, Antebrazos",
            Description = "Colgado de la barra, elevar las piernas completamente rectas hasta tocar la barra con los pies.",
            Icon = "📐",
            Instructions = new()
            {
                "Cuelga de la barra con codos bloqueados y escápulas activas.",
                "Eleva las piernas rectas sin balanceo hasta tocar la barra entre tus manos.",
                "Baja de forma controlada resistiendo la gravedad."
            },
            Tips = new() { "Cero balanceo o kipping de cadera." },
            ProgressionPrevious = "Hanging Knee Raises (rodillas al pecho)",
            ProgressionNext = "Dragon Flag"
        },
        new Exercise
        {
            Id = "core-2",
            Name = "Dragon Flag",
            Category = ExerciseCategory.Core,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Recto abdominal completo, Oblicuos, Dorsal ancho",
            SecondaryMuscles = "Glúteos, Lumbares",
            Description = "El mítico ejercicio de Bruce Lee: cuerpo suspendido en el aire apoyado solo sobre la parte alta de la espalda.",
            Icon = "🐉",
            Instructions = new()
            {
                "Acuéstate en un banco sujetando los bordes por detrás de tu cabeza.",
                "Eleva todo el torso y las piernas formando una sola tabla rígida hacia el techo.",
                "Desciende lentamente manteniendo el cuerpo recto hasta que casi toque el banco.",
                "Vuelve a subir contrayendo abdomen y dorsales."
            },
            Tips = new() { "No dobles la cadera; el cuerpo debe actuar como un tablón de madera rígido." },
            ProgressionPrevious = "Hanging Leg Raises + Negativas de Dragon Flag",
            ProgressionNext = "Dragon Flag con piernas separadas / a una pierna"
        },
        new Exercise
        {
            Id = "core-3",
            Name = "Windshield Wipers (Limpiaparabrisas en Barra)",
            Category = ExerciseCategory.Core,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Oblicuos externos e internos, Core rotacional, Dorsales",
            SecondaryMuscles = "Antebrazos",
            Description = "Colgado en barra o en suelo, rotar las piernas rectas de lado a lado como un limpiaparabrisas.",
            Icon = "🚗",
            Instructions = new()
            {
                "Eleva las piernas rectas a la vertical colgado en barra.",
                "Gira las piernas hacia la izquierda hasta que queden casi paralelas al suelo.",
                "Regresa al centro y gira hacia la derecha con control absoluto."
            },
            Tips = new() { "Fuerza rotacional y antirotacional clave para la Bandera Humana." },
            ProgressionPrevious = "Hanging Leg Raises",
            ProgressionNext = "Human Flag"
        },
        new Exercise
        {
            Id = "core-4",
            Name = "Plancha Abdominal con Antebrazos",
            Category = ExerciseCategory.Core,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Transverso del abdomen, Recto anterior",
            SecondaryMuscles = "Glúteos, Hombros",
            Description = "Isométrico clásico de estabilización del core sobre los antebrazos.",
            Icon = "🛡️",
            Instructions = new()
            {
                "Apoya los antebrazos paralelos en el suelo y la punta de los pies.",
                "Línea recta de cabeza a talones con retroversión de cadera.",
                "Aprieta abdomen y glúteos fuertemente sin dejar caer la pelvis."
            },
            Tips = new() { "Más efectivo aguantar 45 segundos con tensión máxima que 2 minutos relajado." },
            ProgressionPrevious = "Plancha de rodillas",
            ProgressionNext = "Hollow Body y L-Sit"
        },

        // ==================== EQUILIBRIO & MOVILIDAD ====================
        new Exercise
        {
            Id = "skill-0",
            Name = "Retroversión y Anteversión Pélvica (Control de Pelvis)",
            Category = ExerciseCategory.Core,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Transverso del abdomen, Glúteo mayor, Recto abdominal",
            SecondaryMuscles = "Psoas ilíaco, Erectores espinales",
            Description = "El control biomecánico angular más importante de la calistenia: basculación de la pelvis hacia adelante (anteversión) o hacia atrás (retroversión).",
            Icon = "🔄",
            Instructions = new()
            {
                "Acuéstate boca arriba con rodillas dobladas y pies en el suelo.",
                "Retroversión Pélvica: Contrae glúteos y abdomen para pegar toda la columna lumbar al piso, eliminando cualquier hueco.",
                "Anteversión Pélvica: Arquea la zona lumbar despegándola del suelo formando un túnel.",
                "Aprende a sostener la retroversión pélvica mientras extiendes piernas y brazos (postura Hollow Body)."
            },
            Tips = new()
            {
                "La retroversión pélvica es obligatoria en Planche, Pino y L-Sit para no quebrar la columna como un plátano.",
                "La anteversión relaja el core y disipa la fuerza transmitida a través de la fascia."
            },
            ProgressionPrevious = "Movilidad pélvica en cuadrupedia (Cat-Cow)",
            ProgressionNext = "Hollow Body Hold y Planche"
        },
        new Exercise
        {
            Id = "planche-esp-1",
            Name = "Straddle Planche Press (L-Sit a Straddle Planche)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Deltoides anterior, Bíceps distal, Serrato anterior",
            SecondaryMuscles = "Trapecio, Core, Glúteo medio",
            Description = "Ejercicio específico de fuerza concéntrica: elevar el cuerpo desde L-Sit o suelo hasta la Straddle Planche con brazos 100% rectos.",
            Icon = "🦅",
            Instructions = new()
            {
                "Inicia en posición de L-Sit en paralelas con piernas abiertas o en el suelo.",
                "Inclina los hombros fuertemente hacia adelante mientras abres las piernas en V.",
                "Empuja el suelo separando escápulas y eleva la cadera hasta la altura de los hombros.",
                "Sostén 2 segundos arriba en Straddle Planche antes de descender."
            },
            Tips = new()
            {
                "No dobles los codos durante la fase concéntrica; la subida proviene del empuje escapular y deltoides.",
                "Requiere gran compresión y flexibilidad activa de abductores."
            },
            ProgressionPrevious = "L-Sit + Straddle Planche estática",
            ProgressionNext = "Full Planche Press"
        },
        new Exercise
        {
            Id = "planche-esp-2",
            Name = "Descenso Excéntrico de Pino a Planche (Handstand Negatives)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Elite,
            TargetMuscles = "Deltoides anterior, Pectoral superior, Tendón del bíceps",
            SecondaryMuscles = "Core, Serratos, Muñecas",
            Description = "Negativa de máxima tensión: descender desde pino vertical hasta la horizontal de Straddle o Full Planche resistiendo la gravedad.",
            Icon = "⏱️",
            Instructions = new()
            {
                "Sube a pino libre o con pies tocando suavemente la pared.",
                "Abre las piernas en Straddle y adelanta los hombros por delante de las muñecas.",
                "Frena la caída en 4 a 5 segundos lentos hasta alcanzar la posición horizontal exacta.",
                "Aguanta 1 segundo en la plancha antes de apoyar los pies."
            },
            Tips = new()
            {
                "La fase excéntrica genera el mayor estímulo de hipertrofia y adaptación en el tendón del bíceps.",
                "Series cortas de 2 a 3 repeticiones con descanso completo."
            },
            ProgressionPrevious = "Straddle Planche de 6s + Wall HSPU",
            ProgressionNext = "Planche to Handstand concéntrico"
        },
        new Exercise
        {
            Id = "planche-esp-3",
            Name = "Elevaciones a Planche con Banda Elástica (Banded Planche Raises)",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides anterior, Serrato anterior, Pectoral",
            SecondaryMuscles = "Core, Lumbares",
            Description = "Elevación dinámica con brazos rectos desde posición de flexión hasta la horizontal asistida por banda elástica.",
            Icon = "⚡",
            Instructions = new()
            {
                "Fija una banda elástica en una barra alta y colócala en tu cadera.",
                "Colócate en posición de flexión con manos al ancho de hombros.",
                "Con brazos bloqueados, empuja el suelo y eleva todo el cuerpo hasta la horizontal.",
                "Baja de forma controlada y repite."
            },
            Tips = new()
            {
                "Permite acumular volumen dinámico de alta calidad reduciendo el riesgo de sobrecarga en el codo.",
                "Reduce el grosor de la banda gradualmente."
            },
            ProgressionPrevious = "Pseudo Planche Push-ups",
            ProgressionNext = "Straddle Planche libre"
        },
        new Exercise
        {
            Id = "planche-esp-4",
            Name = "Planche Leans con Pies Elevados",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Deltoides anterior, Muñecas, Serratos",
            SecondaryMuscles = "Core, Bíceps",
            Description = "Inclinación de plancha con los pies colocados sobre un cajón o banco a la misma altura de los hombros.",
            Icon = "📐",
            Instructions = new()
            {
                "Coloca las manos en suelo o paralelas y los pies sobre un cajón a la altura de los hombros.",
                "Alinea el cuerpo en tabla horizontal recta.",
                "Desplaza los hombros hacia adelante 20 cm por delante de las muñecas.",
                "Sostén la postura isométrica durante 15 a 20 segundos marcando protracción."
            },
            Tips = new()
            {
                "Al tener los pies a la altura de los hombros, la carga angular replica fielmente la Full Planche.",
                "Retroversión pélvica activa en todo momento."
            },
            ProgressionPrevious = "Planche Leans en suelo",
            ProgressionNext = "Tuck Planche y Pseudo Planche Push-ups"
        },
        new Exercise
        {
            Id = "skill-1",
            Name = "Pino Libre (Handstand)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Avanzado,
            TargetMuscles = "Deltoides, Trapecio superior, Serrato anterior",
            SecondaryMuscles = "Muñecas (flexores), Core, Glúteos",
            Description = "Equilibrio invertido sobre las manos alineando muñecas, hombros, cadera y pies.",
            Icon = "🤸",
            Instructions = new()
            {
                "Manos al ancho de hombros con dedos abiertos en garra sobre el suelo.",
                "Patea con una pierna hasta la vertical bloqueando brazos.",
                "Abre los hombros por completo (flexión de hombro de 180°).",
                "Ajusta el equilibrio aplicando presión con la punta de los dedos si caes hacia la espalda."
            },
            Tips = new() { "Aprende primero a caer rodando o pirueteando hacia un lado para perder el miedo." },
            ProgressionPrevious = "Pino mirando a la pared (Wall Handstand)",
            ProgressionNext = "Handstand Push-up libre y Pino a una mano"
        },
        new Exercise
        {
            Id = "skill-2",
            Name = "Wall Handstand (Pino mirando a la pared)",
            Category = ExerciseCategory.Estaticos,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Deltoides, Trapecios, Serratos",
            SecondaryMuscles = "Core",
            Description = "Pino con el pecho y nariz mirando a la pared para corregir la postura y evitar la espalda arqueada.",
            Icon = "🧱",
            Instructions = new()
            {
                "Sube caminando con los pies por la pared hasta quedar a pocos centímetros de ella.",
                "Empuja fuerte el suelo alejando los hombros del suelo.",
                "Toca la pared solo con las puntas de los pies y la nariz."
            },
            Tips = new() { "La mejor herramienta para aprender la línea gimnástica perfecta." },
            ProgressionPrevious = "Pike push-ups",
            ProgressionNext = "Pino libre sin pared"
        },
        new Exercise
        {
            Id = "skill-3",
            Name = "Acondicionamiento y Movilidad de Muñecas",
            Category = ExerciseCategory.Empuje,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Flexores y extensores de muñeca, Pronadores/Supinadores",
            SecondaryMuscles = "Fascia palmar",
            Description = "Serie de estiramientos dinámicos y cargas en cuadrupedia para blindar las muñecas.",
            Icon = "🤲",
            Instructions = new()
            {
                "En cuadrupedia, coloca las palmas en suelo con dedos hacia el frente, hacia los lados y hacia las rodillas.",
                "Balancéate suavemente hacia adelante y atrás aplicando carga progresiva.",
                "Apoya el dorso de las manos en el suelo y abre y cierra los dedos."
            },
            Tips = new() { "Realizar siempre antes de cada sesión de Planche, Pino o Fondos." },
            ProgressionPrevious = "Calentamiento simple",
            ProgressionNext = "Entrenamiento con peso corporal"
        },
        new Exercise
        {
            Id = "mob-shoulder-cars",
            Name = "Círculos Controlados de Hombro (CARs)",
            Category = ExerciseCategory.Movilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Deltoides y manguito rotador",
            SecondaryMuscles = "Escápulas y espalda alta",
            Description = "Recorrido activo y lento del hombro para explorar su rango sin impulso.",
            RecommendedSets = 2,
            RecommendedDose = "3-5 círculos por lado",
            Icon = "🔄",
            Instructions = new()
            {
                "De pie, mantén el tronco quieto y el brazo extendido junto al cuerpo.",
                "Eleva el brazo al frente y dibuja un círculo amplio sin arquear la espalda.",
                "Haz el recorrido de vuelta despacio y repite en la dirección contraria."
            },
            Tips = new() { "Usa un rango cómodo y reduce el círculo si aparece dolor agudo." },
            ProgressionPrevious = "Círculos pequeños sin molestias",
            ProgressionNext = "Círculos más amplios con control"
        },
        new Exercise
        {
            Id = "mob-thoracic-rotation",
            Name = "Rotación Torácica en Cuadrupedia",
            Category = ExerciseCategory.Movilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Columna torácica y espalda alta",
            SecondaryMuscles = "Hombros y core",
            Description = "Rotación suave de la parte alta de la espalda, manteniendo las caderas estables.",
            RecommendedSets = 2,
            RecommendedDose = "6-8 repeticiones por lado",
            Icon = "🌀",
            Instructions = new()
            {
                "Colócate en cuadrupedia con manos bajo hombros y rodillas bajo caderas.",
                "Apoya una mano detrás de la cabeza y lleva el codo hacia el suelo.",
                "Abre el codo hacia el techo sin mover la pelvis y vuelve lentamente."
            },
            Tips = new() { "Acompaña el giro con la respiración; no tires del cuello con la mano." },
            ProgressionPrevious = "Rotación corta y cómoda",
            ProgressionNext = "Rotación con pausa al abrir"
        },
        new Exercise
        {
            Id = "mob-ankle-knee-wall",
            Name = "Rodilla a la Pared para Tobillo",
            Category = ExerciseCategory.Movilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Sóleo y gemelos",
            SecondaryMuscles = "Tobillo y pie",
            Description = "Práctica controlada de dorsiflexión útil para sentadillas y aterrizajes.",
            RecommendedSets = 2,
            RecommendedDose = "8-10 repeticiones por lado",
            Icon = "🦶",
            Instructions = new()
            {
                "Apoya un pie frente a una pared y mantén el talón completamente en el suelo.",
                "Lleva la rodilla hacia la pared siguiendo la dirección de los dedos.",
                "Aléjala un poco si toca con facilidad y repite sin rebotar."
            },
            Tips = new() { "El talón no debe despegarse; trabaja sin dolor ni presión punzante." },
            ProgressionPrevious = "Rodilla a pared con apoyo cercano",
            ProgressionNext = "Aumentar gradualmente la distancia del pie"
        },
        new Exercise
        {
            Id = "mob-wrist-rocks",
            Name = "Balanceos de Muñeca en Cuadrupedia",
            Category = ExerciseCategory.Movilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Flexores y extensores de muñeca",
            SecondaryMuscles = "Antebrazos y manos",
            Description = "Carga gradual de muñecas con apoyo de manos antes de movimientos de empuje.",
            RecommendedSets = 2,
            RecommendedDose = "8-10 balanceos suaves",
            Icon = "🤲",
            Instructions = new()
            {
                "Apoya las manos debajo de los hombros y abre los dedos sobre una superficie estable.",
                "Desplaza el pecho unos centímetros hacia delante y vuelve al centro.",
                "Mantén las palmas apoyadas y distribuye el peso entre todos los dedos."
            },
            Tips = new() { "Empieza con poco peso y detente si sientes dolor agudo, hormigueo o adormecimiento." },
            ProgressionPrevious = "Apoyo cómodo con brazos descargados",
            ProgressionNext = "Aumentar poco a poco el desplazamiento"
        },
        new Exercise
        {
            Id = "yoga-cat-cow",
            Name = "Gato y Vaca",
            Category = ExerciseCategory.Yoga,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Columna y espalda",
            SecondaryMuscles = "Abdomen y hombros",
            Description = "Alternancia de flexión y extensión suave de la columna coordinada con la respiración.",
            RecommendedSets = 2,
            RecommendedDose = "6-8 ciclos respiratorios",
            Icon = "🐈",
            Instructions = new()
            {
                "Empieza en cuadrupedia con cuello alineado con el torso.",
                "Al exhalar, redondea la espalda y lleva suavemente el mentón hacia el pecho.",
                "Al inhalar, vuelve a una posición neutra y abre el pecho sin colapsar la zona lumbar."
            },
            Tips = new() { "Haz un recorrido cómodo; no fuerces el cuello ni busques el máximo arco lumbar." },
            ProgressionPrevious = "Respiración tranquila en cuadrupedia",
            ProgressionNext = "Movilizar cada segmento con más control"
        },
        new Exercise
        {
            Id = "yoga-downward-dog",
            Name = "Perro Boca Abajo Adaptado",
            Category = ExerciseCategory.Yoga,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Hombros, espalda y pantorrillas",
            SecondaryMuscles = "Isquiotibiales y muñecas",
            Description = "Postura invertida adaptable para enlazar hombros, cadera y piernas sin perseguir talones al suelo.",
            RecommendedSets = 2,
            RecommendedDose = "20-30 segundos",
            Icon = "🐕",
            Instructions = new()
            {
                "Desde cuadrupedia, apoya bien las manos y separa los dedos.",
                "Eleva las caderas y lleva el pecho hacia los muslos, flexionando las rodillas si lo necesitas.",
                "Respira con calma y vuelve a cuadrupedia para salir de la postura."
            },
            Tips = new() { "Prioriza una espalda larga sobre estirar las piernas; reduce el tiempo si molesta la muñeca." },
            ProgressionPrevious = "Postura de mesa estable",
            ProgressionNext = "Extender gradualmente una pierna y luego la otra"
        },
        new Exercise
        {
            Id = "yoga-child-pose",
            Name = "Postura del Niño con Alcance",
            Category = ExerciseCategory.Yoga,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Espalda alta y hombros",
            SecondaryMuscles = "Caderas y tobillos",
            Description = "Pausa de respiración con alcance de brazos; puede hacerse con apoyo bajo las rodillas.",
            RecommendedSets = 2,
            RecommendedDose = "20-40 segundos",
            Icon = "🧘",
            Instructions = new()
            {
                "Desde cuadrupedia, lleva lentamente la cadera hacia los talones.",
                "Extiende los brazos al frente o déjalos junto al cuerpo, según resulte cómodo.",
                "Respira con amplitud y vuelve a la posición inicial sin prisa."
            },
            Tips = new() { "Coloca una manta bajo las rodillas o el torso; no fuerces la flexión de cadera." },
            ProgressionPrevious = "Cuadrupedia cómoda",
            ProgressionNext = "Añadir un alcance lateral suave"
        },
        new Exercise
        {
            Id = "yoga-low-lunge",
            Name = "Zancada Baja de Yoga",
            Category = ExerciseCategory.Yoga,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Flexores de cadera y cuádriceps",
            SecondaryMuscles = "Glúteos y tobillo",
            Description = "Apertura gradual de la parte frontal de la cadera con apoyo de rodilla.",
            RecommendedSets = 2,
            RecommendedDose = "20-30 segundos por lado",
            Icon = "🌿",
            Instructions = new()
            {
                "Desde una zancada, apoya la rodilla trasera sobre una manta si hace falta.",
                "Activa suavemente el glúteo de la pierna atrasada y lleva la pelvis apenas hacia delante.",
                "Mantén el torso alto, respira y cambia de lado."
            },
            Tips = new() { "Busca tensión leve en la cadera, no presión en la zona lumbar ni en la rodilla." },
            ProgressionPrevious = "Zancada corta con apoyo estable",
            ProgressionNext = "Aumentar suavemente el alcance de brazos"
        },
        new Exercise
        {
            Id = "flex-half-split",
            Name = "Media Apertura de Isquiotibiales",
            Category = ExerciseCategory.Flexibilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Isquiotibiales",
            SecondaryMuscles = "Pantorrilla y cadera",
            Description = "Estiramiento gradual de la parte posterior del muslo con apoyo de manos.",
            RecommendedSets = 2,
            RecommendedDose = "20-30 segundos por lado",
            Icon = "📐",
            Instructions = new()
            {
                "Desde una zancada baja, lleva la cadera hacia atrás y extiende la pierna delantera.",
                "Mantén la rodilla ligeramente desbloqueada y apoya las manos en bloques o en el muslo.",
                "Inclina el torso desde la cadera solo hasta sentir tensión leve."
            },
            Tips = new() { "No rebotes ni bloquees con fuerza la rodilla; respira sin aumentar el dolor." },
            ProgressionPrevious = "Bisagra de cadera con rodilla flexionada",
            ProgressionNext = "Extender gradualmente la rodilla manteniendo la espalda larga"
        },
        new Exercise
        {
            Id = "flex-frog",
            Name = "Apertura de Aductores en Rana",
            Category = ExerciseCategory.Flexibilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Aductores",
            SecondaryMuscles = "Caderas y glúteos",
            Description = "Posición de suelo para explorar la apertura de cadera con el peso sostenido por los antebrazos.",
            RecommendedSets = 2,
            RecommendedDose = "20-30 segundos",
            Icon = "🐸",
            Instructions = new()
            {
                "Colócate en cuadrupedia y separa las rodillas poco a poco sobre una superficie acolchada.",
                "Mantén los tobillos alineados con las rodillas y apoya los antebrazos.",
                "Desplaza la cadera apenas hacia atrás y vuelve al centro si la tensión aumenta."
            },
            Tips = new() { "No fuerces la apertura ni cargues la rodilla; usa una separación cómoda." },
            ProgressionPrevious = "Cuadrupedia con rodillas bajo las caderas",
            ProgressionNext = "Ampliar la postura en pequeños incrementos"
        },
        new Exercise
        {
            Id = "flex-seated-pike",
            Name = "Pike Sentado con Bisagra de Cadera",
            Category = ExerciseCategory.Flexibilidad,
            Difficulty = DifficultyLevel.Intermedio,
            TargetMuscles = "Isquiotibiales y cadera",
            SecondaryMuscles = "Pantorrillas y espalda",
            Description = "Flexión de cadera sentada para trabajar el alcance hacia los pies sin tirar de la espalda.",
            RecommendedSets = 2,
            RecommendedDose = "6-8 respiraciones",
            Icon = "🧭",
            Instructions = new()
            {
                "Siéntate sobre una manta con las piernas al frente y rodillas ligeramente flexionadas.",
                "Alarga la espalda y gira desde la cadera para inclinar el torso hacia delante.",
                "Apoya las manos donde llegues y regresa al sentarte alto."
            },
            Tips = new() { "No rebotes ni busques tocar los pies; una tensión leve y controlada es suficiente." },
            ProgressionPrevious = "Bisagra sentada con rodillas flexionadas",
            ProgressionNext = "Reducir poco a poco la flexión de rodillas sin perder la espalda larga"
        },
        new Exercise
        {
            Id = "flex-figure-four",
            Name = "Figura Cuatro de Cadera en el Suelo",
            Category = ExerciseCategory.Flexibilidad,
            Difficulty = DifficultyLevel.Principiante,
            TargetMuscles = "Glúteos y rotadores externos de cadera",
            SecondaryMuscles = "Cadera y zona lumbar",
            Description = "Estiramiento tumbado de cadera con intensidad fácil de regular.",
            RecommendedSets = 2,
            RecommendedDose = "20-30 segundos por lado",
            Icon = "🪷",
            Instructions = new()
            {
                "Túmbate boca arriba con ambas rodillas flexionadas.",
                "Apoya un tobillo sobre el muslo contrario, por encima de la rodilla.",
                "Acerca las piernas al torso solo hasta sentir una tensión cómoda y cambia de lado."
            },
            Tips = new() { "Mantén la cabeza y los hombros relajados; no empujes la rodilla con fuerza." },
            ProgressionPrevious = "Rodillas flexionadas con pies apoyados",
            ProgressionNext = "Acercar gradualmente el muslo al torso"
        }
    };

    // ==================== RUTINAS ESPECÍFICAS PARA SACAR CADA TRUCO ====================
    private readonly List<WorkoutRoutine> _routines = new()
    {
        // 1. FRONT LEVER
        new WorkoutRoutine
        {
            Id = "unlock-front-lever",
            Title = "Ruta al Front Lever: De Cero a Palanca Horizontal",
            Subtitle = "Protocolo de extensión isométrica dorsal y fuerza de brazos rectos",
            Level = DifficultyLevel.Avanzado,
            CategoryTag = "Estáticos",
            Icon = "📏",
            BadgeColor = "warning",
            EstimatedDuration = "55 min",
            Goal = "Construir la fuerza de depresión escapular y extensión dorsal para sostener la palanca frontal.",
            Prerequisites = "12 dominadas pronas estrictas y 8 elevaciones de piernas a la barra (Toes to Bar).",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "iso-6", ExerciseName = "Front Lever Holds (Tuck / Straddle / Full)", Sets = 5, RepsOrDuration = "6-8 seg", RestSeconds = 120, RirRecommendation = "RIR 1-2", Notes = "Brazos totalmente rectos, empujando la barra hacia los muslos." },
                new RoutineExercise { ExerciseId = "pull-10", ExerciseName = "Front Lever Raises (elevaciones a la barra)", Sets = 4, RepsOrDuration = "4-5 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Subir con brazos rectos desde abajo hasta la horizontal." },
                new RoutineExercise { ExerciseId = "pull-10", ExerciseName = "Front Lever Pull-ups (en Tuck o Adv)", Sets = 4, RepsOrDuration = "5 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Traccionar llevando la barra hacia el ombligo." },
                new RoutineExercise { ExerciseId = "core-2", ExerciseName = "Dragon Flag Isométrico en Banco", Sets = 4, RepsOrDuration = "12-15 seg", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Tensión monolítica en la pared abdominal sin doblar cadera." }
            }
        },

        // 2. FULL PLANCHE
        new WorkoutRoutine
        {
            Id = "unlock-planche",
            Title = "Ruta a la Full Planche: Dominio de la Gravedad",
            Subtitle = "Acondicionamiento de tendones de bíceps, protracción y palanca anterior",
            Level = DifficultyLevel.Elite,
            CategoryTag = "Estáticos",
            Icon = "🦅",
            BadgeColor = "danger",
            EstimatedDuration = "60 min",
            Goal = "Desarrollar la fuerza de empuje de brazos rectos para suspender el cuerpo horizontalmente.",
            Prerequisites = "15 fondos en paralelas profundos y 15 flexiones pseudo planche con inclinación alta.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "iso-1", ExerciseName = "Planche Holds (Tuck / Adv / Straddle / Full)", Sets = 5, RepsOrDuration = "5-7 seg", RestSeconds = 150, RirRecommendation = "RIR 1", Notes = "Protracción escapular máxima y codos 100% bloqueados." },
                new RoutineExercise { ExerciseId = "push-3", ExerciseName = "Pseudo Planche Push-ups con pausa arriba", Sets = 4, RepsOrDuration = "6 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Pausa de 2 segundos en el bloqueo arriba con máxima inclinación." },
                new RoutineExercise { ExerciseId = "push-4", ExerciseName = "Planche Leans en Paralelas", Sets = 4, RepsOrDuration = "15 seg", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Avanzar los hombros muy por delante de las muñecas." },
                new RoutineExercise { ExerciseId = "push-13", ExerciseName = "Elevaciones Zanetti con brazos rectos", Sets = 3, RepsOrDuration = "8 reps", RestSeconds = 60, RirRecommendation = "RIR 3", Notes = "Carga ligera (2kg) para estimular el colágeno del tendón del bíceps." }
            }
        },

        // 3. BACK LEVER
        new WorkoutRoutine
        {
            Id = "unlock-back-lever",
            Title = "Ruta al Back Lever: Movilidad y Extensión Isométrica",
            Subtitle = "Apertura escapular posterior, german hang y bloqueo dorsal",
            Level = DifficultyLevel.Intermedio,
            CategoryTag = "Estáticos",
            Icon = "🔄",
            BadgeColor = "primary",
            EstimatedDuration = "45 min",
            Goal = "Aprender a suspender el cuerpo horizontalmente boca abajo con seguridad para los codos.",
            Prerequisites = "30s de German Hang sin dolor de hombros y 10 fondos en paralelas.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "iso-7", ExerciseName = "Back Lever Holds (Tuck / Straddle / Full)", Sets = 4, RepsOrDuration = "8-10 seg", RestSeconds = 120, RirRecommendation = "RIR 1-2", Notes = "Apretar glúteos y mantener abdomen cerrado." },
                new RoutineExercise { ExerciseId = "pull-11", ExerciseName = "Skin the Cat en Anillas o Barra", Sets = 4, RepsOrDuration = "4 reps lentas", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Control absoluto del rango de estiramiento posterior." },
                new RoutineExercise { ExerciseId = "pull-11", ExerciseName = "German Hang Activo", Sets = 3, RepsOrDuration = "25-30 seg", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Extensión de hombros profunda y controlada." },
                new RoutineExercise { ExerciseId = "push-9", ExerciseName = "Fondos en Paralelas", Sets = 3, RepsOrDuration = "10 reps", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Cadencia 2-0-1 con pecho amplio." }
            }
        },

        // 4. MUSCLE-UP
        new WorkoutRoutine
        {
            Id = "unlock-muscle-up",
            Title = "Desbloqueo del Muscle-Up: Potencia y Transición",
            Subtitle = "Tracción explosiva al esternón y rotación limpia sobre la barra",
            Level = DifficultyLevel.Avanzado,
            CategoryTag = "Potencia",
            Icon = "👑",
            BadgeColor = "warning",
            EstimatedDuration = "50 min",
            Goal = "Conseguir el primer Muscle-Up estricto sin subida en pollo ni patadas compensatorias.",
            Prerequisites = "10-12 dominadas pronas estrictas al pecho y 15 fondos en paralelas.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "pull-8", ExerciseName = "Intentos o Negativas de Muscle-Up", Sets = 5, RepsOrDuration = "2-3 reps", RestSeconds = 120, RirRecommendation = "RIR 1", Notes = "Rotación sincronizada de muñecas y torso sobre la barra." },
                new RoutineExercise { ExerciseId = "pull-4", ExerciseName = "Dominadas Explosivas al Esternón", Sets = 4, RepsOrDuration = "5 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Tirón tan veloz que la barra alcance el pecho bajo o abdomen." },
                new RoutineExercise { ExerciseId = "push-10", ExerciseName = "Fondos en Barra Recta", Sets = 4, RepsOrDuration = "8 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Bajar el esternón hasta rozar la barra horizontal." },
                new RoutineExercise { ExerciseId = "iso-10", ExerciseName = "L-Sit en Paralelas", Sets = 3, RepsOrDuration = "15-20 seg", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Compresión del core necesaria para la trayectoria del tirón." }
            }
        },

        // 5. CALISTENIA CON LASTRE (STREET LIFTING)
        new WorkoutRoutine
        {
            Id = "unlock-weighted",
            Title = "Street Lifting: Calistenia con Lastre (Fuerza 5x5)",
            Subtitle = "Sobrecarga progresiva para batir récords en Dominadas y Fondos",
            Level = DifficultyLevel.Avanzado,
            CategoryTag = "Lastre",
            Icon = "🏋️",
            BadgeColor = "info",
            EstimatedDuration = "60 min",
            Goal = "Incrementar la fuerza absoluta y densidad miofibrilar con cinturón de lastre y discos.",
            Prerequisites = "15 dominadas y 20 fondos estrictos con peso corporal antes de añadir lastre.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "pull-7", ExerciseName = "Dominadas Lastradas con Cinturón", Sets = 5, RepsOrDuration = "5 reps (Pesadas)", RestSeconds = 150, RirRecommendation = "RIR 1-2", Notes = "Cadencia 2-0-1. Barbilla pasando holgadamente la barra." },
                new RoutineExercise { ExerciseId = "push-12", ExerciseName = "Fondos Lastrados en Paralelas", Sets = 5, RepsOrDuration = "5 reps (Pesadas)", RestSeconds = 150, RirRecommendation = "RIR 1-2", Notes = "Bajar a 90° exactos y empujar explosivo hasta bloquear codos." },
                new RoutineExercise { ExerciseId = "pull-1", ExerciseName = "Dominadas con Peso Corporal (Back-off set)", Sets = 3, RepsOrDuration = "10 reps rápidas", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Bombeo de hipertrofia tras las series pesadas." },
                new RoutineExercise { ExerciseId = "push-9", ExerciseName = "Fondos en Paralelas con pausa de 2s", Sets = 3, RepsOrDuration = "10 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Pausa isométrica en el punto más profundo." }
            }
        },

        // 6. PINO / HANDSTAND & HSPU
        new WorkoutRoutine
        {
            Id = "unlock-handstand",
            Title = "Maestría del Pino Libre (Handstand & HSPU)",
            Subtitle = "Alineación vertical perfecta, equilibrio de dedos y empuje en pino",
            Level = DifficultyLevel.Avanzado,
            CategoryTag = "Pino",
            Icon = "🤸‍♂️",
            BadgeColor = "success",
            EstimatedDuration = "50 min",
            Goal = "Dominar el equilibrio libre sobre las manos y construir fuerza para flexiones en pino.",
            Prerequisites = "30s de plancha alta sólida y 10 Pike Push-ups.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "skill-1", ExerciseName = "Pino Libre (Handstand) - Práctica de Balance", Sets = 6, RepsOrDuration = "20-30 seg", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Dedos curvados en garra sobre el suelo; empujar el suelo alejando orejas." },
                new RoutineExercise { ExerciseId = "push-6", ExerciseName = "Wall Handstand Push-up (HSPU) o Negativas", Sets = 4, RepsOrDuration = "4-6 reps", RestSeconds = 120, RirRecommendation = "RIR 1-2", Notes = "Trayectoria en trípode con codos a 45°." },
                new RoutineExercise { ExerciseId = "skill-2", ExerciseName = "Pino mirando a la pared (Wall Handstand)", Sets = 4, RepsOrDuration = "30-45 seg", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Tocar la pared solo con nariz y puntas de pies." },
                new RoutineExercise { ExerciseId = "push-5", ExerciseName = "Pike Push-ups elevados en cajón", Sets = 3, RepsOrDuration = "10 reps", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Hombros y tríceps al fallo técnico." }
            }
        },

        // 7. ONE ARM PULL-UP (OAPU)
        new WorkoutRoutine
        {
            Id = "unlock-oapu",
            Title = "Ruta a la Dominada a Una Mano (One Arm Pull-Up)",
            Subtitle = "Fuerza unilateral excéntrica, dominadas arqueras y potencia de agarre",
            Level = DifficultyLevel.Elite,
            CategoryTag = "Potencia",
            Icon = "🧗‍♂️",
            BadgeColor = "danger",
            EstimatedDuration = "55 min",
            Goal = "Desarrollar la fuerza unilateral para subir a la barra con un solo brazo.",
            Prerequisites = "Dominada lastrada con +40% de peso corporal y 18 dominadas estrictas.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "pull-6", ExerciseName = "Negativas de OAPU a una mano (5-6 segundos)", Sets = 4, RepsOrDuration = "2 reps / brazo", RestSeconds = 150, RirRecommendation = "RIR 1", Notes = "Control excéntrico bajando milímetro a milímetro." },
                new RoutineExercise { ExerciseId = "pull-5", ExerciseName = "Dominadas Arqueras en Barra", Sets = 4, RepsOrDuration = "5 reps / lado", RestSeconds = 120, RirRecommendation = "RIR 2", Notes = "El brazo de apoyo se mantiene recto como un arco." },
                new RoutineExercise { ExerciseId = "pull-1", ExerciseName = "Bloqueos Isométricos a 90° con un brazo asistido", Sets = 3, RepsOrDuration = "6-8 seg / lado", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Mantener el codo flexionado resistiendo el descenso." },
                new RoutineExercise { ExerciseId = "iso-13", ExerciseName = "Dead Hang a Una Mano en Barra", Sets = 3, RepsOrDuration = "25-30 seg / lado", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Fuerza terminal de antebrazo y dedos." }
            }
        },

        // 8. BANDERA HUMANA (HUMAN FLAG)
        new WorkoutRoutine
        {
            Id = "unlock-flag",
            Title = "Desbloqueo de la Bandera Humana (Human Flag)",
            Subtitle = "Par de fuerzas laterales, oblicuos de titanio y control escapular",
            Level = DifficultyLevel.Avanzado,
            CategoryTag = "Estáticos",
            Icon = "🚩",
            BadgeColor = "warning",
            EstimatedDuration = "45 min",
            Goal = "Aprender a suspenderse horizontalmente en poste vertical perpendicular al suelo.",
            Prerequisites = "12 dominadas pronas, 15 fondos y Windshield Wipers de 10 reps.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "iso-8", ExerciseName = "Human Flag Holds (Tuck o Straddle)", Sets = 5, RepsOrDuration = "4-6 seg / lado", RestSeconds = 120, RirRecommendation = "RIR 1-2", Notes = "Brazo inferior empuja el poste hacia arriba; superior ancla el tirón." },
                new RoutineExercise { ExerciseId = "iso-8", ExerciseName = "Human Flag Raises (elevaciones en poste)", Sets = 4, RepsOrDuration = "4 reps / lado", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Elevar el torso de forma lateral sin balanceo de cadera." },
                new RoutineExercise { ExerciseId = "core-3", ExerciseName = "Windshield Wipers en Barra", Sets = 4, RepsOrDuration = "8-10 reps", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Rotación lateral de piernas rectas para oblicuos." },
                new RoutineExercise { ExerciseId = "push-5", ExerciseName = "Pike Push-ups profundas", Sets = 3, RepsOrDuration = "10 reps", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Fuerza de hombro para el brazo de empuje inferior." }
            }
        },

        // 9. ANILLAS & IRON CROSS
        new WorkoutRoutine
        {
            Id = "unlock-rings",
            Title = "Maestría en Anillas: Inestabilidad 3D & Iron Cross Prep",
            Subtitle = "Soporte RTO, transición estricta y preparación de tendones para la Cruz",
            Level = DifficultyLevel.Elite,
            CategoryTag = "Estáticos",
            Icon = "⭕",
            BadgeColor = "danger",
            EstimatedDuration = "60 min",
            Goal = "Dominar la superficie más inestable de la calistenia y construir fuerza articular.",
            Prerequisites = "15 fondos en paralelas y soporte en anillas de 30s sin temblores.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "iso-9", ExerciseName = "Iron Cross con Banda en Anillas", Sets = 5, RepsOrDuration = "6-8 seg", RestSeconds = 150, RirRecommendation = "RIR 1-2", Notes = "Brazos totalmente rectos a 90° del torso con falso agarre." },
                new RoutineExercise { ExerciseId = "pull-9", ExerciseName = "Ring Muscle-Up con False Grip", Sets = 4, RepsOrDuration = "3-4 reps", RestSeconds = 120, RirRecommendation = "RIR 2", Notes = "Transición lenta sin salto ni patada." },
                new RoutineExercise { ExerciseId = "push-11", ExerciseName = "Fondos en Anillas con RTO al bloquear", Sets = 4, RepsOrDuration = "8 reps", RestSeconds = 90, RirRecommendation = "RIR 2", Notes = "Rotación de anillas a 45° hacia afuera arriba." },
                new RoutineExercise { ExerciseId = "iso-14", ExerciseName = "Ring Support Hold (RTO Hold)", Sets = 4, RepsOrDuration = "25 seg", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Máxima depresión de hombros y codos bloqueados." }
            }
        },

        // 10. CIMIENTOS / FULL BODY BASE
        new WorkoutRoutine
        {
            Id = "unlock-basics",
            Title = "Cimientos de Calistenia: Requisitos Base de Fuerza",
            Subtitle = "El punto de partida obligatorio para construir tus primeras 15 dominadas y 20 fondos",
            Level = DifficultyLevel.Principiante,
            CategoryTag = "Cimientos",
            Icon = "🛡️",
            BadgeColor = "success",
            EstimatedDuration = "45 min",
            Goal = "Construir los cimientos anatómicos antes de intentar trucos avanzados.",
            Prerequisites = "Ganas de aprender y disciplina constante.",
            Exercises = new()
            {
                new RoutineExercise { ExerciseId = "pull-3", ExerciseName = "Dominadas Australianas (Remos)", Sets = 4, RepsOrDuration = "10-12 reps", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Retracción escapular firme al tocar el pecho." },
                new RoutineExercise { ExerciseId = "push-1", ExerciseName = "Flexiones Estándar estrictas", Sets = 4, RepsOrDuration = "10-15 reps", RestSeconds = 75, RirRecommendation = "RIR 2", Notes = "Pecho al suelo y codos en 45°." },
                new RoutineExercise { ExerciseId = "legs-1", ExerciseName = "Sentadillas al Aire Profundas", Sets = 4, RepsOrDuration = "20 reps", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Romper el paralelo con talones en suelo." },
                new RoutineExercise { ExerciseId = "iso-12", ExerciseName = "Hollow Body Hold", Sets = 3, RepsOrDuration = "30-40 seg", RestSeconds = 60, RirRecommendation = "RIR 2", Notes = "Retroversión pélvica protegiendo la zona lumbar." }
            }
        }
    };

    private readonly List<string> _quotes = new()
    {
        "«La gravedad es tu único oponente. Conviértela en tu mayor aliada.»",
        "«En calistenia no levantamos peso externo; conquistamos nuestro propio cuerpo.»",
        "«La constancia vence al talento cuando el talento no se cuelga de la barra a diario.»",
        "«Una repetición estricta vale más que diez repeticiones con balanceo.»",
        "«El dolor del esfuerzo es temporal; la satisfacción del primer Muscle-Up es para siempre.»"
    };

    public IReadOnlyList<Exercise> GetExercises() => _exercises;
    public IReadOnlyList<WorkoutRoutine> GetRoutines() => _routines;
    public string GetRandomQuote()
    {
        var random = new Random();
        return _quotes[random.Next(_quotes.Count)];
    }
}

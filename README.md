Workouts - Щоденник тренувань

Тема проєкту (варіант 3): Щоденник тренувань: заняття, види спорту, вправи; обсяги й динаміка за тижнями.

Вебзастосунок призначений для ведення особистого обліку спортивних тренувань, фіксації виконаних вправ за різними видами спорту та аналізу тренувальних обсягів і прогресу за тижнями. Проєкт розроблено для спортсменів-аматорів та всіх, хто хоче систематизувати власну фізичну активність.

Особливість проєкту:

У застосунку буде реалізовано контроль тижневої норми тренувального навантаження та автоматичне попередження про ризик перетренованості. Система порівнюватиме сумарну тривалість та обсяг тренувань поточного тижня із цільовим показником користувача і середнім обсягом за попередні тижні, сповіщаючи про недовиконання плану або надто різке зростання навантаження.

	Діаграма класів
```mermaid
classDiagram
    class Workout {
        +int Id
        +string Title
        +DateOnly PerformedOn
        +int DurationMinutes
        +int WarmupMinutes
        +decimal? DistanceKm
        +WorkoutIntensity Intensity
        +string? Notes
        +int SportId
        +int ExerciseId
    }
    class Sport {
        +int Id
        +string Name
    }
    class Exercise {
        +int Id
        +string Name
    }
    class WorkoutIntensity {
        <<enumeration>>
        Low
        Moderate
        High
    }
    Sport "1" --> "*" Workout
    Exercise "1" --> "*" Workout
    Workout --> WorkoutIntensity
```

## Знімки екрана

![Перелік тренувань](docs/workouts-list.png)

![Створення тренування](docs/workout-create.png)

![Зведення тренувань](docs/summary.png)
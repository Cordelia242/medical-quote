# Aplicacion de Principios SOLID

## Principios Aplicados

### Principio de Sustitución de Liskov
Se aplico este principio en la entidad [UserBase](./Entities/UserBase.cs) la cual tiene el metodo login que se usa en las clases heredadas de paciente y doctor.

### Principio de Segregación de interfaces
Se aplico este principio al segregar las interfaces de los repositorios por entidad en la carpeta de interfaces [interfaces](./Interfaces/Repositories/), y de modo parecido, tambien se segregaron los controladores tanto de doctor como de paciente dependiendo de las funcionalidades que manejen.

### Principio de Responsabilidad Unica
Se abstrajeron los servicios de modo que cada interfaz tenga una responsabilidad unica, del mismo modo las entidades no dependen de ninguna implementacion de algun servicio.

### Principio de Inversión de dependencias
Todas las implementaciones de persistencia de datos o incluso encriptacion de contrasenas esta abstraido por medio de interfaces.
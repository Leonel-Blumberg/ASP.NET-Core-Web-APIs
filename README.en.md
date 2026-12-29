*[Leer en español](README.md)*

# ASP.NET Core Web APIs

REST Web APIs built with ASP.NET Core and Entity Framework Core on .NET 10.

They all share the same foundation: Entity Framework Core with migrations, an
in-memory repository behind an interface, custom middleware, and validation
attributes written by hand.

## Projects

### TareasAPI

A **List** has many **Tasks**. Each task can have **Notes**, which are not
persisted to the database and live in an in-memory repository.

| Method | Route | What it does |
|---|---|---|
| GET | `api/listas` | All lists |
| GET | `api/listas/{id}` | One list with its tasks |
| GET | `api/listas/{nombre}` | Search lists by name |
| POST | `api/listas` | Create a list |
| PUT | `api/listas/{id}` | Update a list |
| DELETE | `api/listas/{id}` | Delete a list |
| GET | `api/tareas?completadas=&listaId=` | Tasks, with optional filters |
| GET | `api/tareas/{id}` | One task, with the `incluir-lista` header |
| GET | `api/tareas/{titulo}` | Search tasks by title |
| POST | `api/tareas` | Create a task |
| PUT | `api/tareas/{id}` | Update a task |
| DELETE | `api/tareas/{id}` | Delete a task |
| GET | `api/notas` | All notes |
| GET | `api/notas/{id}` | One note |
| GET | `api/notas/nota-tarea/{tareaId}` | Notes belonging to a task |
| POST | `api/notas` | Create a note |
| PUT | `api/notas/{id}` | Update a note |
| DELETE | `api/notas/{id}` | Delete a note |
| GET | `api/tiempos-de-vida` | Shows the difference between Transient, Scoped, and Singleton |

### RecetasAPI

A **Category** has many **Recipes**. Each recipe can have **Comments**, which
are also kept in memory rather than persisted. The structure mirrors the
previous project, solved over a different domain.

| Method | Route | What it does |
|---|---|---|
| GET | `api/categorias` | All categories |
| GET | `api/categorias/{id}` | One category |
| GET | `api/categorias/{texto}` | Search categories by name |
| POST | `api/categorias` | Create a category |
| PUT | `api/categorias/{id}` | Update a category |
| DELETE | `api/categorias/{id}` | Delete a category |
| GET | `api/recetas` | All recipes |
| GET | `api/recetas/{id}` | One recipe |
| GET | `api/recetas/{texto}` | Search recipes by title |
| POST | `api/recetas` | Create a recipe |
| PUT | `api/recetas/{id}` | Update a recipe |
| DELETE | `api/recetas/{id}` | Delete a recipe |
| GET | `api/comentarios` | All comments |
| GET | `api/comentarios/{id}` | One comment |
| GET | `api/comentarios/{texto}` | Search comments by text |
| POST | `api/comentarios` | Create a comment |
| PUT | `api/comentarios/{id}` | Update a comment |
| DELETE | `api/comentarios/{id}` | Delete a comment |
| GET | `api/tiempos-de-vida` | Shows the difference between Transient, Scoped, and Singleton |

### GimnasioAPI

A gym runs **Classes**. Each class belongs to a **Discipline** and is taught by
one or more **Instructors**. Each instructor's role, lead or substitute, belongs
to that pairing rather than to the instructor, so the many-to-many relationship
has its own join entity. Students leave **Reviews**, identified by `Guid`, which
live in memory and never reach the database.

On top of the shared foundation, this project adds DTOs mapped with AutoMapper,
so that no entity ever enters or leaves through the API, and partial updates
with `JsonPatchDocument`.

| Method | Route | What it does |
|---|---|---|
| GET | `api/disciplinas` | All disciplines |
| GET | `api/disciplinas/{id}` | One discipline with its classes |
| POST | `api/disciplinas` | Create a discipline |
| PUT | `api/disciplinas/{id}` | Update a discipline |
| PATCH | `api/disciplinas/{id}` | Partially update a discipline |
| DELETE | `api/disciplinas/{id}` | Delete a discipline, if it has no classes |
| GET | `api/instructores` | All instructors |
| GET | `api/instructores/{id}` | One instructor with their classes |
| POST | `api/instructores` | Create an instructor |
| PUT | `api/instructores/{id}` | Update an instructor |
| PATCH | `api/instructores/{id}` | Partially update an instructor |
| DELETE | `api/instructores/{id}` | Delete an instructor |
| GET | `api/instructores-coleccion/{ids}` | Several instructors by comma-separated ids |
| POST | `api/instructores-coleccion` | Create several instructors at once |
| GET | `api/clases?disciplinaId=&activa=` | Classes, with optional filters |
| GET | `api/clases/{id}` | One class, with the `incluir-disciplina` header |
| GET | `api/clases/{nombre}` | Search classes by name |
| POST | `api/clases` | Create a class with its instructors and roles |
| PUT | `api/clases/{id}` | Update a class and replace its instructors |
| PATCH | `api/clases/{id}` | Partially update a class |
| DELETE | `api/clases/{id}` | Delete a class |
| GET | `api/clases/{claseId}/resenas` | Reviews of a class |
| GET | `api/clases/{claseId}/resenas/{guid}` | One review |
| POST | `api/clases/{claseId}/resenas` | Create a review |
| GET | `api/tiempos-de-vida` | Shows the difference between Transient, Scoped, and Singleton |

### EventosAPI

A production company runs **Events** at different **Venues**. **Users** sign up,
register for events, and leave **Questions** on them, which live in memory and
never reach the database. The date of each **Registration** belongs to that
pairing, so the many-to-many relationship between events and users has its own
join entity.

On top of the DTOs and PATCH from GimnasioAPI, this project adds users with
Identity, JWT tokens, and claim-based permissions. Events, venues, and questions
can be read without a token. Registering for an event or leaving a question
requires one. Administration requires a token with the administrator claim. The
access code of private events is stored hashed. Invitations are encrypted and
expire. The configuration is validated at startup.

| Method | Route | What it does |
|---|---|---|
| POST | `api/usuarios/registro` | Sign up a user and return their token |
| POST | `api/usuarios/login` | Return a user's token |
| GET | `api/usuarios/renovar-token` | Renew the token |
| GET | `api/usuarios/yo` | Your own details |
| PATCH | `api/usuarios/yo` | Partially update your own details |
| GET | `api/usuarios` | All users |
| POST | `api/usuarios/hacer-admin` | Make a user an administrator |
| POST | `api/usuarios/remover-admin` | Remove a user's administrator claim |
| GET | `api/lugares` | All venues |
| GET | `api/lugares/{id}` | One venue with its events |
| POST | `api/lugares` | Create a venue |
| DELETE | `api/lugares/{id}` | Delete a venue, if it has no events |
| GET | `api/lugares-coleccion/{ids}` | Several venues by comma-separated ids |
| POST | `api/lugares-coleccion` | Create several venues at once |
| GET | `api/eventos?lugarId=&desde=` | Events, with optional filters |
| GET | `api/eventos/{id}` | One event, with the `incluir-lugar` header |
| GET | `api/eventos/{titulo}` | Search events by title |
| POST | `api/eventos` | Create an event |
| PUT | `api/eventos/{id}` | Update an event |
| PATCH | `api/eventos/{id}` | Partially update an event |
| DELETE | `api/eventos/{id}` | Delete an event and its registrations |
| GET | `api/eventos/{id}/invitacion` | Generate an invitation to the event |
| GET | `api/eventos/invitacion?token=` | The event of an invitation |
| GET | `api/eventos/{eventoId}/inscripciones` | Users registered for an event |
| GET | `api/eventos/{eventoId}/inscripciones/mia` | Your own registration, with its ticket code |
| POST | `api/eventos/{eventoId}/inscripciones` | Create your own registration |
| POST | `api/eventos/{eventoId}/inscripciones/lote` | Register several users at once |
| DELETE | `api/eventos/{eventoId}/inscripciones/mia` | Delete your own registration |
| POST | `api/entradas/validar` | Validate a ticket code |
| GET | `api/eventos/{eventoId}/consultas` | Questions about an event |
| GET | `api/eventos/{eventoId}/consultas/{id}` | One question |
| POST | `api/eventos/{eventoId}/consultas` | Create a question |
| DELETE | `api/eventos/{eventoId}/consultas/{id}` | Delete your own question |

## Prerequisites

To open and run these projects in your local environment, you need the following installed:

* .NET 10 SDK
* Visual Studio 2026 or Visual Studio Code
* SQL Server LocalDB

## How to run the projects

1. Clone or download this repository to your computer.
2. Open the `.slnx` file of the project you want to try.
3. Create the database by applying the migrations. From the Package Manager Console, `Update-Database`, or from a terminal in the project folder, `dotnet ef database update`.
4. Press **Start** (or F5) to run the API.

Each project ships an `.http` file with sample requests ready to send from the
editor.

The connection string points to `(localdb)\MSSQLLocalDB`. If you use a different
server, change it in the project's `appsettings.Development.json` file.

EventosAPI also needs a key to sign its tokens, which goes in user secrets and
not in the repository. Set it before step 3, from a terminal in the project
folder, with
`dotnet user-secrets set "LlaveJWT" "<key of 32 characters or more>"`.

---

## Author

**Leonel Maximiliano Blumberg**<br>
Software Developer | .NET · C# · ASP.NET · SQL | Systems Engineering Student

[LinkedIn](https://www.linkedin.com/in/leonel-blumberg) · [GitHub](https://github.com/Leonel-Blumberg) · [Email](mailto:leonelblumberg.it@gmail.com)

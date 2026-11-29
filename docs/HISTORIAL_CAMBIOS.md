# Historial de cambios - Backend RUMB

El repositorio de Azure "RNI - Mujeres Buscadoras - Backend" (rama `develop`) existe desde el 2026-11-22. Las entradas anteriores
no traen commit; sus fechas son las de cada jornada de trabajo.

Cómo ejecutar, patrones y contrato: [README](../README.md).

## Estado vigente (2026-11-24)

> Las secciones con fecha registran lo que se sabía ese día, y algunas ya no aplican. Si dos partes se contradicen, vale la más
> reciente. Oracle cambia sin pasar por este repositorio: antes de asumir un dato de la base, hay que revisar el diccionario.

| Tema | Estado |
|---|---|
| **Borradores** (`api/borradores`) | **Funcionan** contra Oracle y se probaron desde el front con una sesión real |
| **`GET api/personas/mi-personas`** | Funciona con la conexión local de usuario personal. Con `USR_RUMB` responde 500 hasta que el DBA dé el permiso (`permisos_usr_rumb_para_dba_2026-11-24.sql`) |
| **`POST api/solicitudes/transmitir`** | **Implementado (`5bac3c3`), sin probar contra Oracle.** Compila sin errores ni advertencias (2026-11-24). Requiere correr antes `ajustes_transmision_rumb_2026-11-24.sql` |
| **`GET api/solicitudes`, `GET {id}` y descarga de documentos** | En `5bac3c3`. La bandeja filtra por número, nombre, documento y estado. `GET {id}` devuelve la solicitud completa con sus tablas, y con eso el front muestra la consulta y genera la colilla. `POST api/solicitudes` y `PUT {id}/secciones/1` se eliminaron: solo se transmite |
| **Valoración y Devoluciones** | Sin implementar en este backend |
| **Catálogos** | Rol (343), firma (351), tipo de solicitud (356), estados (308), respuestas (360) y solo texto (371) en `ParametrosRumb` |
| **Modelo EF** | Regenerado desde el diagnóstico del 2026-11-24 (29 entidades, sin `Persona`), más las columnas de la Fase 0 |
| **`RUMB.PREGUNTA`** | 190 filas (bloques y preguntas; 6 y 128 inactivas). La entidad EF tiene sus 13 columnas; el texto se mapea como `TextoPregunta` |

### Reglas para continuar el trabajo

- **Oracle:** los cambios se ejecutan a mano en SQL Developer. Cada entrega es un `.sql` para F5, 100 % ASCII (tildes con `NCHR`),
  con `SET DEFINE OFF`, validaciones antes de cambiar nada y una tabla de verificación al final.
- **Usuario de auditoría:** `USR_CREA` y `USR_MODIFICA` guardan el Vivanto ID, que llega como parámetro `IdUsuario`. El backend no lo lee del token.
- **Roles y permisos:** todavía no se implementan. Saldrán de Vivanto Auth; `super_admin` no existe para RUMB.
- **FastAPI:** el backend FastAPI del paquete `mujeres-buscadoras` quedará en desuso. No se usa ni se modifica.
- **Contrato:** el mock del front no define los endpoints. La norma son los requisitos que están en `docs/` del repositorio del front.
- **Catálogos:** las opciones salen de `COMPONENTES_VIVANTO.DIST_CATALOGO`. Antes de crear uno, hay que consultar
  `GET api/catalogos` de Transversal para no duplicarlo.
- **Transmisión:** nunca se transmite a partir de un borrador. Se toman los datos actuales del formulario.

## Cronología

| Fecha | Qué pasó |
|---|---|
| 2026-11-19 | **Esqueleto .NET 8** que replica `RNI - VIVANTO - NUEVO RUV - Backend`: 10 proyectos, una sola API, JWT de Transversal, Docker y pipeline. Sin endpoints de negocio. |
| 2026-11-19 | **Catálogo "Tipo de campo"** en Transversal de pruebas (`DIST_CATALOGO`, padre 269, opciones 270 a 281). |
| 2026-11-19 | **Catálogo de preguntas:** `preguntas.xlsx` (366 filas) y el script de la tabla `RUMB.PREGUNTA`. La carga falla con ORA-01950 porque RUMB no tiene cuota en el tablespace. |
| 2026-11-20 | **Modelo de datos:** diccionario de las 24 tablas de RUMB, decisiones sobre catálogos y personas, y 23 entidades EF generadas con `HasDefaultSchema("RUMB")`. |
| 2026-11-20 | **Primeros endpoints:** bandeja, consulta, creación y Sección 1 de la solicitud, y búsqueda en `MI_PERSONAS`. El usuario de auditoría sale del token. |
| 2026-11-20 | **Conexión temporal con `USR_DIGITACION`** en user-secrets y prueba local en el puerto 5199: lee `MI_PERSONAS`, pero no tiene permisos sobre RUMB (ORA-00942). |
| 2026-11-21 | **Usuario de auditoría = Vivanto ID** en el cuerpo (`IdUsuario`), como Nuevo RUV; el backend ya no lee el token. **Conexión con `USR_RUMB`**, corrección de **Oracle 19c** (la bandeja fallaba con ORA-00904 "FALSE") y **clave del JWT** en una variable de Windows, para aceptar los tokens reales de Sinapsis. |
| 2026-11-21 | **Cambios en la base:** RUMB ya tiene cuota y sus 24 tablas están en `TBS_DATOS`. `RUMB.PREGUNTA` se recreó con otra estructura y tiene 5 filas. |
| 2026-11-21 | **Revisión del token en Nuevo RUV:** cómo se valida, qué endpoints lo exigen y dos riesgos de seguridad por escalar. |
| 2026-11-21 | **Conexión local con un usuario personal** (21:43), en lugar de `USR_RUMB`. |
| 2026-11-22 | **Nombres de `MI_PERSONAS`:** `GET api/personas/mi-personas` devuelve nombres y apellidos con la primera letra de cada palabra en mayúscula (`FormatoTexto.NombrePropio`, con el patrón `es-CO` de `ToTitleCaseEs` del RUV). Solo cambia la respuesta; la tabla no se toca. |
| 2026-11-22 | **Primer endpoint conectado al front:** `mi-personas` autocompleta nombres en las secciones 1 y 2. |
| 2026-11-22 | **Revisión del estado real** del código y de Oracle. Corrige lo registrado sobre la cuota y sobre los permisos de `USR_RUMB`. |
| 2026-11-22 | **Se eliminaron los tres endpoints de `api/catalogos`** y el cliente de Transversal, que nada usaba. |
| 2026-11-22 | **La base cambió durante el día:** ya no existen `RUMB.PERSONA` ni `RUMB.CATALOGO`, y las tablas hijas usan `PER_ID`. El backend quedó desfasado y la bandeja responde 500. |
| 2026-11-22 | **Primer commit** del repositorio (`8733622`), rama `develop`. |
| 2026-11-23 | `b6e5301`: se registra en git la eliminación de `api/catalogos` y del cliente de Transversal. |
| 2026-11-23 | **Diagnóstico completo de la base:** 23 tablas, diferencias con EF, permisos y bloqueos. |
| 2026-11-23 | **Borradores en Oracle** (`3aed930`): `api/borradores`, archivos aparte y limpieza automática a los 7 días de la última edición. El front los usa desde `2e4658b`. |
| 2026-11-23 | **Catálogos en Transversal de pruebas:** Rol de personas (343), Tipo de firma (351) y Tipo de solicitud (356). El backend todavía no los usa. |
| 2026-11-23 | **Propuesta de firmas, huellas y Anexos: Hechos Declarados**, con scripts. Ejecución sin confirmar. |
| 2026-11-23 | **Preguntas de las tablas de respuestas:** Excel de 156 filas con Id de 1 a 156 y script de carga. Resultado sin confirmar. |
| 2026-11-23 | **Respuestas binarias:** catálogo 360 (361 Sí, 362 No) e `IND_RESPUESTA` en `NUMBER(20)`. Se ajustan las entidades de `LABORES_BUSQUEDA_RESP` y `VIOLENCIA_SOBREVINIENTE_RESP`. |
| 2026-11-24 | **Correcciones del modelo** (`correcciones_modelo_rumb_2026-11-24.sql`, aplicado): la obligatoriedad sale del formulario, `IND_RESPUESTA` obligatorio en las 4 tablas de respuestas (372 para solo texto), `BARRIO_CONTACTO` y Anexos mapeados. |
| 2026-11-24 | **Transmisión** (`5bac3c3`): `POST api/solicitudes/transmitir` recibe multipart (`Datos` en JSON + un archivo por clave). Valida personas, roles, PER_ID en `MI_PERSONAS`, preguntas por bloque y respuestas permitidas, archivos y firmas. Arma el número `NUM_FUD` = `CODIGO_VALIDACION` (`GeneradorNumeroSolicitud`, probado con los 3 casos de la guía), guarda los archivos en `solicitudes/{número}/{soportes\|firmas}/` y escribe las tablas de RUMB y el estado 310 en una transacción. Elimina el borrador; si algo falla, borra los archivos escritos. Responde 409 si el número ya existe. |
| 2026-11-24 | **Fase 0 pendiente** (`ajustes_transmision_rumb_2026-11-24.sql`, sin correr): `NOM_IDENTITARIO`, `FEC_NACIMIENTO` e `ID_PAIS_NACIONALIDAD` en `PERSONA_AFECTADA`; `CODIGO_VALIDACION` en 30; `TIPO_CONTENIDO` en `DOCUMENTO_APORTADO`; `NOM_DOCUMENTO` en 255; `DESC_RESPUESTA` en 500. |
| 2026-11-24 | **Bandeja de solicitudes** (`5bac3c3`): `GET api/solicitudes` agrega el filtro `IdEstado` (catálogo 308, estado vigente de `ESTADO_SOLICITUD`), el número con guiones (`NumeroSolicitudColilla`), el estado, el funcionario de la Sección 7 (`VERIFICA_PROCED`) y los nombres como en `mi-personas`. El número se compara por sus dígitos y el nombre con y sin tildes. SQL revisado con `ToQueryString` para Oracle 19c, sin ejecutar contra la base. |
| 2026-11-24 | **Solicitud transmitida completa** (`5bac3c3`): `GET api/solicitudes/{id}` sigue el patrón de `GetFudByIdAsync` de Nuevo RUV. El repositorio usa `FindByCondition(...).AsSplitQuery().Include(...)`, con `Include` filtrados por `IND_ACTIVO`. El servicio usa `_mapper.Map<SolicitudDto>` y agrega el número de la colilla y las personas de `MI_PERSONAS` (`GetPersonasAsync`). Hay 24 DTO, uno por tabla y con los nombres de la entidad, mapeados con `CreateMap` simple. No exponen `URL_DOCUMENTO`: los archivos se bajan por `documentos/{tipo}/{id}`. Se eliminó `SolicitudResumenDto`, que quedó sin uso. Verificado en una consola: AutoMapper válido, una solicitud armada por `ConstructorSolicitud` pasa al DTO sin perder datos y EF compila la consulta. |
| 2026-11-24 | **Contrato con el front tras los ajustes del 21/11 y 24/11** (front `6168d6a` y `3e16e55`): sin cambios de código en este repositorio. Se comparó lo que envía el panel con `TransmisionService`. Detalle en [la sección del 2026-11-24](#2026-11-24---contrato-con-el-front-tras-los-ajustes-del-2111). |
| 2026-11-25 | **Estado actual (Sección 3):** la transmisión ya no exige "exactamente un estado en SI". Solo rechaza "encontrada con vida" (3) y "encontrada sin vida" (5) en SI a la vez (`EstadosEncontrada` en `TransmisionService`); "continúa desaparecida" (2) es independiente. El front deja de enviar la pregunta 4 ("con vida pero sin reencuentro"), que se inactiva con `inactivar_pregunta_4_rumb_2026-11-25.sql` después de publicar el front. |
| 2026-11-25 | **Se elimina el anexo de hechos declarados:** sale `HechoDeclarado` del contrato de transmisión (`TransmisionSolicitudDto` y sus DTO de denuncia, entidad y protección), sus validaciones en `TransmisionService` (bloques 148, 150, 152, 155, 186 y 188) y `AgregarHechoDeclarado` en `ConstructorSolicitud`. `ValidarRespuestas` ya no admite respuestas libres ni repetidas por pregunta (solo las usaba el anexo). También sale de `GET` de la solicitud (`SolicitudDto.HechoDeclarado`, los 6 DTO de lectura, sus mapeos y los `Include` del repositorio). Las entidades y las tablas `RUMB.HECHO_DECLARADO`, `DENUNCIA_PREVIA`, `DENUNCIA_PREVIA_ENTIDAD`, `ATENCION_PROTECCION_RESP`, `HECHO_DECLARADO_PERSONA_AFECTADA` y `HECHO_DECLARADO_RESP` se conservan con lo ya transmitido. Un front anterior que aún envíe `HechoDeclarado` no falla: el campo se ignora. |
| 2026-11-25 | **Versión final de `RUMB.PREGUNTA`:** el script `version_final_preguntas_rumb_2026-11-25.sql` deja 170 filas con ids del 1 al 170 en el orden del formulario (borra las solicitudes transmitidas, que eran de prueba). `TransmisionService` usa los bloques nuevos: estado actual 1, labores de búsqueda 7, 29, 46, 56, 61, 70 y 81, violencias 88 y 118, daños 129. Las preguntas excluyentes siguen siendo 3 (con vida) y 5 (sin vida). El script, el backend y el front se publican juntos. |
| 2026-11-26 | **MI_PERSONAS deja de ser obligatoria al transmitir** (pedido de Diego): `PersonaTransmisionDto.PerId` es opcional y la persona trae su identificación (`IdTipoDocumento`, `NumeroDocumento`, nombres y apellidos). Sin PER_ID, `TransmisionService` la busca por tipo y número (si hay varios registros, el que coincide con los nombres sin tildes; si ninguno, el de menor PER_ID) y, si no está o es "Sin documento" (`IdTipoSinDocumento` = 8), la crea en `MI_PERSONAS` con nombres en mayúsculas, documento y fecha de nacimiento (`CreateMiPersonaAsync`), dentro de la misma transacción de la solicitud. El PER_ID sale de `ParametrosRumb:SecuenciaPerId` si se configura; si no, de un trigger (`RETURNING PER_ID`). Sin nacionalidad por ahora. El número único usa el documento digitado si la solicitante es nueva. `mi-personas` devuelve también `FechaNacimiento` (`PER_FCH_NACIMIENTO`). Compila sin errores ni advertencias; **sin probar contra Oracle**: falta confirmar el trigger o la secuencia y el permiso de INSERT (`prueba_insert_mi_personas_2026-11-26.sql`). |
| 2026-11-27 | **`CARACT_DIF`: nombre de la comunidad étnica en tres columnas** (pedido de Diego): salen `NOM_CONSEJO_COMUNITARIO`, `NOM_KUMPANIA`, `NOM_VITSA`, `NOM_PUEBLO_INDIGENA`, `NOM_RESGUARDO`, `NOM_ORGANIZACION`, `NOM_RAIZAL` y `NOM_COMUNIDAD` de la entidad y el contexto; entran `NOM_CONSE_ORGANI_COMUNI`, `NOM_KUMPANIA_VITSA` y `NOM_PUEBLO_RESGUARDO` (`NomConseOrganiComuni`, `NomKumpaniaVitsa`, `NomPuebloResguardo`) en la entidad, `CaractDifDto`, `CaracterizacionTransmisionDto` y `ConstructorSolicitud`. Base: `caract_dif_nombres_etnicos_2026-11-27.sql` y `renombrar_conse_organi_comuni_2026-11-27.sql`. Compila sin errores ni advertencias. |
| 2026-11-27 | **Backend alineado con el diagnóstico de estructura del 27/11** (pedido de Diego: ni una columna fuera de lo que devolvió la consulta). Salen las entidades de las 5 tablas del anexo que ya no existen (`HECHO_DECLARADO`, `HECHO_DECLARADO_RESP`, `HECHO_DECLARADO_PERSONA_AFECTADA`, `DENUNCIA_PREVIA`, `DENUNCIA_PREVIA_ENTIDAD`); `ATENCION_PROTECCION_RESP` sigue mapeada, sin relación. Los borradores apuntan a `JSON_BORRADOR` y `JSON_BORRADOR_ARCHIVO` (mismas columnas). Columnas que dejan de mapearse: `AUTENTICACION_SOLICITUD.ID_SOLICITUD` e `ID_ROL_FIRMANTE`, `DATOS_CONTACTO.ID_SOLICITUD`, `LUGAR_OCURRENCIA.NOM_PROVINCIA_EXTERIOR` y `NOM_CIUDAD_EXTERIOR`, `PERSONA_AFECTADA.FEC_NACIMIENTO` y `NOM_IDENTITARIO`, `VERIFICA_PROCED.NOM_FUNCIONARIO` y `NUM_DOC_FUNCIONARIO`. Se mapea `RUMB.FUNCIONARIO` (`Funcionario`, `IFuncionarioRepository`). **Transmisión:** las firmas cuelgan de su fila de `ROL_PERSONA_SOLICITUD` (el rol del firmante sale de ahí); el funcionario de la Sección 7 D.2 se busca en `MI_PERSONAS` por cédula (`IdTipoDocumentoFuncionario` = 3) o se crea (el nombre completo se reparte en nombres y apellidos), entra a `ROL_PERSONA_SOLICITUD` con el rol 347 y se registra o actualiza en `FUNCIONARIO` (decisión de Diego); `DATOS_CONTACTO` guarda el contacto vigente de cada persona, uno por `PER_ID` + `ID_TIPO_CONTACTO` (decisión de Diego): si no existe se crea, si cambió se actualiza (`FEC_MODIFICA`, `USR_MODIFICA`) y si es igual no se toca; sin cambios en la base; la fecha de nacimiento se escribe en `MI_PERSONAS.PER_FCH_NACIMIENTO` solo si está en NULL (decisión de Diego); el nombre identitario va a `CARACT_DIF.NOM_IDENTITARIO` (decisión de Diego; columna pendiente: `caract_dif_nom_identitario_2026-11-27.sql`); `ESTADO_SOLICITUD` recibe 310 Trasmitida y, en paralelo, 314 Sin valorador (`IdEstadoSinValorador`). **Lectura:** `GET api/solicitudes/{id}` devuelve las firmas desde los roles (con `IdRolFirmante` e `IdPersonaSolicitud`), el contacto vigente de cada persona (`GetContactosVigentesAsync`; con filas repetidas, la más reciente) y `Funcionario`; `EstadoSolicitudDto` agrega `IdEstadoSolicitud`. La bandeja separa `IdEstado` (catálogo 308) de `IdEstadoValoracion` (313), filtra por los dos y por `EnValoracion`, y toma `NombreFuncionario` de `FUNCIONARIO`. `ParametrosRumb`: `IdEstadoSinValorador`, `EstadosSolicitud`, `EstadosValoracion` e `IdTipoDocumentoFuncionario`. Compila sin errores ni advertencias; sin probar contra Oracle. Permisos pendientes del DBA: `SELECT`/`INSERT` y `UPDATE (PER_FCH_NACIMIENTO)` sobre `MI_PERSONAS`, y `FUNCIONARIO` (bloque comentado del script). |
| 2026-11-27 | **Fecha de nacimiento: UPDATE solo si está vacía en MI_PERSONAS.** Antes el UPDATE se enviaba para todas las personas con PER_ID y, como `TRIGG_CAMBIOS_MI_PERSONAS` está inválido en ruvdes (ORA-04098), toda transmisión fallaba. Ahora se consulta primero y solo se actualiza a quien no tiene fecha; esa persona, y crear personas nuevas, siguen fallando mientras el trigger no se corrija. |

---

## 2026-11-19 - Esqueleto

Se armó la solución `MUJERES_BUSCADORAS.API.sln` con la misma estructura del RUV. El módulo **Radicación** es la plantilla
más cercana, y **Digitación** la referencia para los nombres en Oracle.

### Estructura

- **10 proyectos** en las tres carpetas del RUV:
  - Presentation: `MUJERES_BUSCADORAS.API`, `MUJERES_BUSCADORAS.API.Presentation` y `COMMON.API`.
  - Service: `Service.Contracts` y `Service`.
  - Infraestructure: `Contracts`, `Repository`, `Entities`, `Shared` y `LoggerService`.
- **Una sola API desplegable.** Solicitudes, Valoración y Devoluciones van en carpetas dentro de cada capa, porque el front usa
  una sola URL base (`NUXT_PUBLIC_API_URLS_RUMB`) y los tres módulos trabajan sobre la misma solicitud.
- **Paquetes:**
  - EF Core 8.0.22 con `Oracle.EntityFrameworkCore` 8.23.80.
  - AutoMapper 12.0.1, Swashbuckle 8.1.4 y log4net.
  - No se incluyeron librerías de PDF ni de Excel.

### Patrones copiados del RUV

- Repository y RepositoryManager con `Lazy<T>` y `SaveAsync()`. El ServiceManager también usa `Lazy<T>`.
- Todo responde `RespuestaDto { Error, StatusCode, Message, Data }` y los listados `PaginacionResultadoDto<T>`.
- El JSON va en PascalCase (`PropertyNamingPolicy = null`).
- Los DTO son `record` con variantes `ForManipulation`, `ForCreation` y `ForUpdate`. Los mapeos están en `MappingProfile.cs`.
- Un middleware global convierte las excepciones en códigos HTTP.

### Seguridad

- El JWT lo emite TRANSVERSAL.API (`POST api/auth/login`) y se valida con la variable de entorno `NUEVO_RUV`, con emisor `NUEVO_RUV`.
- Todos los controladores llevan `[Authorize]`. En el RUV, en cambio, casi todos lo tienen comentado.
- `ReenvioTokenHandler` reenvía el `Authorization` de la petición a las llamadas a Transversal.

### Integración y despliegue

- **Transversal:** `ITransversalService` consulta países, geografía y catálogos. Los expone en `GET api/catalogos/paises`,
  `GET api/catalogos/geografia/porPadre/{idPadre}/{nivel}` y `GET api/catalogos/porPadre/{idPadre}`.
- **Docker:** `Dockerfile` y `docker-compose.yml`, en el puerto 8090. Los secretos van en un `.env` que no se versiona
  (plantilla en `.env.example`).
- **Pipeline:** `azure-pipelines.yml`.
- **`nuget.config`:** propio, limitado a nuget.org, porque la configuración global de NuGet del equipo de desarrollo apuntaba
  a un origen que no existe.

### Qué quedó vacío

- `ValoracionController` y `DevolucionesController` no tienen acciones; en los `remarks` está la lista de endpoints pendientes.

### Diferencias deliberadas con el RUV

Están en el [README](../README.md#diferencias-deliberadas-con-el-ruv). Las principales:
- `ResponseDto` responde con el código del `RespuestaDto` (404, 409, 422), no con 400 fijo.
- El middleware agrega 409 y 422.
- La API no arranca si falta `NUEVO_RUV`.

---

## 2026-11-19 - Catálogo de tipos de campo y tabla PREGUNTA

### Catálogo 269 en Transversal de pruebas

El padre 269, "RUMB - Mujeres Buscadoras - Tipo de campo", se creó con `POST /api/catalogos` en `COMPONENTES_VIVANTO.DIST_CATALOGO`.

| Id | Código | Tipo SurveyJS en el front |
|---|---|---|
| 270 | TEXTO | `text` |
| 271 | AREA_TEXTO | `comment` |
| 272 | NUMERO | `text` con `inputType: number` |
| 273 | FECHA | `text` con `inputType: date` |
| 274 | CORREO | `text` con `inputType: email` |
| 275 | TELEFONO | `text` con `inputType: tel` |
| 276 | LISTA_DESPLEGABLE | `dropdown` |
| 277 | SI_NO | `boolean` |
| 278 | SELECCION_UNICA | `radiogroup` |
| 279 | SELECCION_MULTIPLE | `checkbox` |
| 280 | FIRMA | `signaturepad` |
| 281 | ARCHIVO | `file` |

No se crearon tipos de estructura (bloque, texto informativo ni bloque repetible). El tipo de cada pregunta sale de cómo la
arma el front, no de su nombre: los documentos y los teléfonos son `TEXTO` que solo admite dígitos, no `NUMERO`.

### Excel de preguntas

`preguntas.xlsx` tiene 366 filas, en el orden de diligenciamiento del front, con los Anexos entre la Sección 5 y la 6.

| Sección | 1 | 2 | 3 | 4 | 5 | Anexos | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| Filas | 63 | 32 | 15 | 107 | 73 | 42 | 2 | 32 |

- **Fuentes:**
  - Las preguntas salen de los esquemas del front (`frontend/utils/schemas/*.ts`).
  - Los subtítulos salen de la lista de variables del 28/07 (`docs/Copia de Lista de variables 28072026 Version.xlsx` del repo del front).
- **El prefijo va solo en títulos y subtítulos, nunca en las preguntas.**
  - Los bloques son de nivel 0, con prefijo `A`, `B`…
  - Los subbloques tienen prefijo `D.1`; solo existen en daños (Sección 5) y en firmas (Sección 7).
- **Preguntas que dependen de otra respuesta:** son hijas, con nivel +1, de la pregunta que las activa. Es el caso de los
  "¿Cuál?" y de los datos de la denuncia.
- **`Id_tipo_campo`:** solo lo llevan las 316 preguntas; los 50 títulos no lo tienen.

### Script de `RUMB.PREGUNTA`

El script (`crear_tabla_pregunta.sql`) se entregó para ejecutarlo a mano en SQL Developer.

- **La tabla:**
  - `ID_PREGUNTA` es identity `BY DEFAULT ON NULL`: acepta los Id del Excel y genera los nuevos.
  - `SUBTITULO` es de 2000 caracteres.
  - Lleva restricciones `_PK` y `_CK`, auditoría y un comentario en cada columna, como en Digitación.
- **Los datos:** 366 INSERT y un COMMIT.
- **Después de la carga:** se crea la FK de `ID_PADRE` hacia la misma tabla y se reajusta la identity.
- **Codificación:**
  - El archivo es 100 % ASCII y cada tilde va como `NCHR(<código>)`.
  - Con `UNISTR` y con tildes directas no cargaban los caracteres del español.
- **No hay FK hacia `DIST_CATALOGO`,** porque está en otro esquema y se consulta por la API.

### Bloqueo: cuota del tablespace (resuelto)

> **Estado al 2026-11-22:** RUMB ya tiene cuota y sus tablas están en `TBS_DATOS`. Los pasos de "Después de la cuota" ya no
> aplican, porque `PREGUNTA` se recreó con otra estructura. Ver [Estado real de la base](#2026-11-22---estado-real-de-la-base).

- La carga falló con **ORA-01950** (sin privilegios en el tablespace `USERS`).
  - Las 24 tablas de RUMB están en `USERS` y RUMB no tiene cuota ahí. La cuota que cuenta es la del dueño del esquema, no la de quien crea el objeto.
  - Por eso **ninguna tabla de RUMB puede guardar filas todavía**, tampoco desde el backend.
- Lo que no lo arregla:
  - `ALTER SESSION SET CURRENT_SCHEMA = RUMB` solo cambia cómo se resuelven los nombres sin prefijo.
  - Entrar como RUMB tampoco, porque el problema es la cuota del dueño.
- **Solución (DBA):** `ALTER USER RUMB QUOTA UNLIMITED ON USERS;` u otro tablespace propio.
- **Después de la cuota:**
  - Hacer `DROP TABLE RUMB.PREGUNTA PURGE`.
  - Poner el tablespace en la línea `DEFINE TABLESPACE_RUMB` y volver a ejecutar el script.
  - La `PREGUNTA` que hay en la base es la versión anterior, con `SUBTITULO` de 1000 caracteres, y una fila del Excel tiene 1063.

---

## 2026-11-20 - Modelo de datos

Se exportó el diccionario de RUMB: una fila por columna con PK, FK, unique, identity y comentarios, más las secuencias y los triggers.

### Las 24 tablas

```
SOLICITUD
├── VERIFICA_PROCED (1:1)
├── VALORACION_SOLICITUD (1:1)
│   ├── OBSERVACION_VALORACION
│   └── DEVOLUCION_SOLICITUD ── DETALLE_DEVOLUCION
├── INF_COMPLEMENTARIA
├── DOCUMENTO_APORTADO
├── ROL_PERSONA_SOLICITUD ── AUTENTICACION_SOLICITUD   (firma y huella)
└── PERSONA_AFECTADA
    ├── CARACT_DIF (1:1) ── CARACT_DISCAPACIDAD
    ├── LUGAR_OCURRENCIA
    ├── ESTADO_ACTUAL
    ├── DANOS_PERCIBIDOS
    ├── LABORES_BUSQUEDA ── LABORES_BUSQUEDA_RESP
    └── VIOLENCIA_SOBREVINIENTE ── VIOLENCIA_SOBREVINIENTE_RESP
PERSONA ── DATOS_CONTACTO
PREGUNTA, CATALOGO   (sin relaciones)
```

- **Claves:**
  - 21 tablas usan identity.
  - `DOCUMENTO_APORTADO`, `OBSERVACION_VALORACION` y `PERSONA_AFECTADA` usan secuencia y trigger (`<TABLA>_SEQ` / `<TABLA>_TRG`).
- No hay vistas, paquetes ni procedimientos.

### Decisiones

- **Catálogos:**
  - `RUMB.CATALOGO` no se usa.
  - Las opciones de respuesta salen de `COMPONENTES_VIVANTO.DIST_CATALOGO`, la misma tabla de los endpoints de catálogos de Transversal.
  - El tipo de documento usa solo el padre 1 ("TIPOLOGIA DOCUMENTOS IDENTIDAD").
  - Los catálogos que se habían creado para RUMB ya no se necesitan.
- **Preguntas:** salen de `RUMB.PREGUNTA`.
- **Personas:**
  - Se consultan en `RUV_TRANSVERSALES.MI_PERSONAS`, solo con `PER_ID`, `PER_TIPODOC`, `PER_DOCUMENTO`, `PER_NOMBRE1`,
    `PER_NOMBRE2`, `PER_APELLIDO1` y `PER_APELLIDO2`.
  - El nombre identitario y la geografía los captura RUMB.
- **Tablas `*_RESP`:** se quedan como están hasta que lo discuta el equipo. La duda es si la respuesta solo puede ser SI/NO o
  también un Id de catálogo.
- **Pendientes del equipo:**
  - El estado de la solicitud: no hay catálogo todavía y no se tomó ninguna decisión.
  - Qué pasa si la persona no está en `MI_PERSONAS`.

### Entidades EF

- Las **23 entidades** de `Entities/Models/MujeresBuscadoras` y `RepositoryMujeresBuscadorasContext.cs` se generaron a partir del
  diccionario, con las convenciones del scaffold de Digitación. Son todas las tablas menos `CATALOGO`.
  - `HasDefaultSchema("RUMB")`, que reemplaza el provisional `RUV_MUJERES_BUSCADORAS`.
  - `NUMBER(18)` → `long`, `NUMBER(1)` → `bool` y `TIMESTAMP` → `DateTime`.
  - Las FK `NUMBER` sin precisión → `long`, para que cuadren con sus PK.
  - `VARCHAR2` con `IsUnicode(false)`, para que Oracle use los índices.
  - Las claves que llenan los triggers van como `ValueGeneratedOnAdd`.
  - La columna `PREGUNTA.PREGUNTA` se llama `TextoPregunta` en la entidad, porque C# no admite una propiedad con el mismo nombre de la clase.
- **`MiPersona`** (7 campos) está aparte, en `RepositoryMujeresBuscadorasContext.MiPersonas.cs`, con `ExcludeFromMigrations`.
  Así no se pierde si se regenera el contexto.
- El generador no quedó en el repositorio. Para regenerar, usar el scaffold que describe el README.

### Defectos del modelo encontrados (sin corregir)

Al 2026-11-22 siguen sin corregir. Todas las tablas están vacías, salvo `PREGUNTA` (5 filas), así que se pueden corregir sin riesgo.

- Hay 2 FK hacia `CATALOGO`, que no se va a usar, y 3 hacia `PERSONA`. Estas últimas se dejan mientras se define qué pasa con las
  personas que no están en `MI_PERSONAS`.
- Unas 18 columnas FK son `NUMBER` sin precisión, mientras las PK son `NUMBER(18)`.
- `DANOS_PERCIBIDOS."FEC _MODIFICA"` tiene un espacio en el nombre.
- Auditoría incompleta:
  - `LABORES_BUSQUEDA` no tiene columnas de auditoría.
  - En otras tres tablas la auditoría acepta nulos.
- `SOLICITUD` no tiene columna de estado.
- `SOLICITUD.ID_DPTO_DECLARA` e `ID_MPIO_DECLARA` no aceptan nulos, pero no aplican cuando se declara en un consulado.
- 235 columnas no tienen comentario, y varios comentarios tienen `?` en lugar de tildes o citan padres de catálogo obsoletos.

---

## 2026-11-20 - Primeros endpoints

| Método | Ruta | Qué hace |
|---|---|---|
| GET | `api/solicitudes` | Bandeja paginada (`PaginaActual`, `TamanoPagina`) con filtros `Numero`, `Nombre` y `Documento`. Ordena por fecha de creación descendente. Sin filtro de estado. |
| GET | `api/solicitudes/{id}` | La solicitud con su Sección 1. |
| POST | `api/solicitudes` | Crea la solicitud con la Sección 1. |
| PUT | `api/solicitudes/{id}/secciones/1` | Reemplaza la Sección 1 completa. |
| GET | `api/personas/mi-personas` | Busca en `MI_PERSONAS` por `IdTipoDocumento` y `NumeroDocumento` (hasta 10 filas). Usa el índice `PER_DOCUMENTO`. |

### Cómo se guarda la Sección 1

- **`SOLICITUD`:** lugar de la declaración, apoyo y autorizaciones de notificación.
- **Personas:**
  - El solicitante y la persona de apoyo van a `RUMB.PERSONA`, unidas a la solicitud con `ROL_PERSONA_SOLICITUD`.
  - Si ya existe una persona con el mismo documento (`PERSONA__UN`), se reutiliza.
  - Si no se requiere apoyo, el rol de apoyo se inactiva.
- **Contactos:**
  - El principal y el alterno van a `DATOS_CONTACTO`, uno por tipo de contacto.
  - Si llegan vacíos, se inactivan.
- **`NUM_FUD`:** es provisional, `RUMB-` más el id con 6 dígitos (`RUMB-000001`).
  - Se inserta con un valor temporal y se actualiza en la misma transacción, porque el id lo genera Oracle.
- **Usuario de auditoría:** `USR_CREA` y `USR_MODIFICA` salían del claim `UserId` del token (`BaseController.ObtenerIdUsuario`).
  Sin ese claim respondía 401. **Se reemplazó el 2026-11-21:** el usuario llega en el cuerpo (ver abajo).
- **Validaciones:**
  - Los errores por campo responden 422 con el detalle, incluidos los campos anidados (`ContactoPrincipal.Correo`).
  - Departamento y municipio son obligatorios mientras la base no acepte nulos.

### `ParametrosRumb`

- La sección `ParametrosRumb` de `appsettings.json` guarda los ids de `DIST_CATALOGO` que el backend necesita para guardar:
  - el tipo de solicitud;
  - los roles de solicitante y de apoyo;
  - los tipos de contacto principal y alterno.
- Esos catálogos todavía no existen en Transversal, así que los valores están en 0. Mientras tanto, crear o guardar responde
  500 con la lista de parámetros que faltan.

---

## 2026-11-20 - Conexión y prueba local

### Cadena de conexión

- La cadena de conexión está en **user-secrets**, fuera de la carpeta del proyecto. El csproj del API tiene el `UserSecretsId`.
  - La clave es `ConnectionStrings:MujeresBuscadorasConnection`.
  - Los appsettings solo traen marcadores.
- En Docker llega por la variable `MB_CONNECTION_STRING` del `.env`.
- **Diferencia con el RUV:** el RUV guarda las cadenas con contraseña en texto plano en los `appsettings.Development.json` y
  `appsettings.Staging.json`. Lo hace en Digitación, Distribución, Radicación y Transversal, y esos archivos están versionados en git.
- **Usuario temporal:** `USR_DIGITACION`, el mismo de Digitación, mientras se definen las credenciales definitivas.

### Prueba local

La prueba se hizo con un token firmado con una clave local, en el puerto 5199.

| # | Prueba | Resultado |
|---|---|---|
| 1 | Llamada sin token | 401 |
| 2 | `MI_PERSONAS` con un documento que no existe | 200, lista vacía, "No se encontró la persona en MI_PERSONAS." |
| 3 | `MI_PERSONAS` con un documento real | 200, encuentra la persona esperada en 0,15 s |
| 4 | `MI_PERSONAS` sin tipo de documento | 422, "El tipo de documento es un campo requerido." |
| 5 | Bandeja | 500: ORA-00942, `USR_DIGITACION` no tiene permisos sobre RUMB |
| 6 | Crear solicitud con `ParametrosRumb` en 0 | 500 con la lista de parámetros faltantes |
| 7 | Crear solicitud con datos inválidos | 422 con los errores por campo |

- La compilación termina sin advertencias.
- **Bloqueo:** `USR_DIGITACION` no tiene ningún GRANT sobre las tablas de RUMB. El DBA debe otorgar SELECT, INSERT y UPDATE al
  usuario de conexión, o hay que cambiar el secreto por un usuario que los tenga.

---

## Propuesta para el envío de los formularios (2026-11-20, sin confirmar)

Se propuso este esquema, pensando en el cambio de cómo el front arma los formularios con SurveyJS:

- **Un `PUT` por sección** que reemplaza la sección completa.
- **Los archivos, las fotos y las firmas se suben aparte** y devuelven un id que la sección guarda. Transversal ya tiene `api/soportes`.
- **`POST api/solicitudes/{id}/transmitir`:** valida lo que ya está guardado. Desde el 2026-11-21 lleva solo `{ IdUsuario }`.
  - En la Sección 7, el botón hace primero el `PUT` de la sección y después transmite.
  - Si la transmisión falla, la Sección 7 queda guardada.

---

## 2026-11-21 - Usuario de auditoría (Vivanto ID), USR_RUMB y Oracle 19c

### De dónde sale el usuario

`USR_CREA` guarda el id del funcionario que diligencia, y `USR_MODIFICA` el del que modifica. Es el **Vivanto ID**: el id de
AdminUsuarios Vivanto, no el del RBAC de Sinapsis ni el de su login.

- **Origen:** `ADMINUSUARIOSVIVANTO.USUARIO.IDUSUARIO`, en la base Oracle de AdminUsuarios (PRUEBASRN en pruebas), no en ruvdes.
- **Cómo lo obtiene Sinapsis** (paquete `vivanto_auth`, repo de Azure "RNI - Sinapsis VivantoAuth"):
  - Al iniciar sesión, un hook busca en `USUARIO` + `PERSONA` el registro cuyo `PERSONA.CORREO` coincide con el correo de la
    sesión, sin distinguir mayúsculas.
  - Guarda en Redis el árbol de roles y perfiles, y `/auth/status` lo devuelve en `user.vivanto`.
  - Si el correo no está en Vivanto, devuelve `vivanto_found: false` y no hay id.
- **Cómo lo usa el front de Nuevo RUV:** `useVivantoUserId()` (`packagesNuevoRUV/transversal`) lee
  `authStore.user.vivanto.vivanto_user_id`. Las páginas lo envían como `IdUsuario` o `IdUsuarioCreacion` en el cuerpo.
- **El token no lo trae:**
  - El JWT que Sinapsis entrega a las APIs .NET (`GET /auth/legacy-token`) solo tiene `sub` (correo), `name`, `iss`, `aud` y `exp`.
  - El de `POST api/auth/login` de Transversal es un stub con `UserId = 1` fijo.
  - El backend del RUV no lee ningún claim: el token solo autoriza la llamada.

### Qué cambió

- `SolicitudForCreationDto` y `SolicitudSeccion1ForUpdateDto` tienen `IdUsuario`, obligatorio y mayor que 0, con el mismo
  mensaje que Radicación. Los servicios lo toman del DTO, como `RadFudForCreationDto.IdUsuario`.
- Se quitaron `BaseController.ObtenerIdUsuario` y `UsuarioNoIdentificadoDto`.
- Todas las rutas siguen exigiendo token (`[Authorize]`) y la validación del JWT es la misma del RUV.
- `MUJERES_BUSCADORAS.API.http` indica que el token se toma de Sinapsis.
- Cada endpoint que guarde (secciones, personas, transmitir, valoración, devoluciones) llevará `IdUsuario` en el cuerpo.

**Riesgo aceptado (igual que en el RUV):** el backend confía en el `IdUsuario` que envía el front. Para que no se pueda
falsificar, habría que agregar `vivanto_user_id` como claim en `/auth/legacy-token`, en el paquete compartido de auth de
Sinapsis, y leerlo del token.

### Conexión con `USR_RUMB`

- El 2026-11-21 la cadena de user-secrets pasó de `USR_DIGITACION` a `USR_RUMB`, un usuario de aplicación.
- Permisos, consultados en el diccionario con ese usuario:
  - Tiene `CREATE SESSION` y los roles `SELECT_RUMB`, `INSERT_RUMB`, `UPDATE_RUMB` y `DELETE_RUMB`.
  - Ve 23 de las 24 tablas de RUMB; no ve `PREGUNTA`.
  - **No tiene permiso sobre `RUV_TRANSVERSALES.MI_PERSONAS`** (ORA-00942).

### Clave del token en local

Un token real de Sinapsis respondía 401 (`The signature key was not found`), porque `launchSettings.json` traía una clave de
desarrollo distinta a la que usa Sinapsis para firmar.

- `NUEVO_RUV` se quitó de los tres perfiles de `launchSettings.json` y de `.vscode/launch.json`.
- Ahora es una variable de entorno de Windows a nivel de usuario, con el mismo valor de `LEGACY_JWT_SECRET` del backend de
  Sinapsis. Así la espera el código, igual que en el RUV, y la clave no llega a git.
- Verificado con el perfil `http`: el token de Sinapsis responde 200, uno firmado con la clave anterior 401 y sin token 401.
- Visual Studio debe reiniciarse después de crear la variable; sin ella la API no arranca.

### Oracle 19c

Con `USR_RUMB` la bandeja llegó a la base por primera vez y falló con **ORA-00904: "FALSE": identificador no válido**.

- **Causa:** ruvdes es Oracle 19.25, y `Oracle.EntityFrameworkCore` 8.23.80 genera SQL de Oracle 23 por defecto, con literales
  `TRUE`/`FALSE`. El RUV usa la misma versión del proveedor sin declarar la compatibilidad.
- **Corrección:** `ConfigureSqlContext` usa `UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19)`.

### Prueba local

La prueba usó un token con el mismo contenido que el de Sinapsis, es decir, sin `UserId`. La compilación termina sin advertencias.

| # | Prueba | Resultado |
|---|---|---|
| 1 | Llamada sin token | 401 |
| 2 | `MI_PERSONAS` | 500: ORA-00942, `USR_RUMB` no tiene el GRANT |
| 3 | `MI_PERSONAS` sin tipo de documento | 422 |
| 4 | Bandeja | **200**, 0 registros (antes ORA-00904) |
| 5 | Crear con `IdUsuario` y `ParametrosRumb` en 0 | 500 con la lista de parámetros faltantes; pasa la validación del usuario |
| 6 | Crear sin `IdUsuario` | 422, "El id del usuario es un campo requerido." |
| 7 | Guardar la Sección 1 con `IdUsuario` = 0 | 422, "El id del usuario debe ser mayor a 0." |
| 8 | Crear sin token | 401 |

---

## 2026-11-21 - Revisión del token en Nuevo RUV

No se cambió nada en el RUV.

- **Validación:** sus cuatro APIs usan el mismo `ConfigureJWT`. Comprueban la firma HS256 con `NUEVO_RUV`, el emisor, la audiencia
  y el vencimiento, con 5 minutos de tolerancia. No leen claims ni roles, y no consultan si el usuario existe.
- **Endpoints que exigen token:** 19 de 129.

  | API | Con token | Total |
  |---|---|---|
  | Transversal (solo Maestras) | 17 | 47 |
  | Distribución | 2 | 61 |
  | Radicación | 0 | 20 |
  | Digitación | 0 | 1 |

- **Riesgos por escalar al equipo:**
  - `POST api/auth/login` de Transversal está abierto y no valida la contraseña: entrega un token válido a cualquiera.
  - La clave de firma está en texto plano en el `docker-compose.yml` del RUV, y como valor predeterminado en el del deploy de
    Sinapsis. Quien lea esos repos puede fabricar tokens.
  - **Efecto en RUMB:** si usa esa misma clave, esos tokens también le sirven, y `mi-personas` devuelve documentos y nombres.

---

## 2026-11-22 - Nombres y conexión con el front

### Nombres de `MI_PERSONAS`

- `Shared/Transversal/FormatoTexto.cs` (`NombrePropio`) se aplica en `MappingProfile.cs` a los dos nombres y los dos apellidos.
- Un valor nulo o vacío se devuelve como `null`. La tabla no se modifica.
- Se verificó a través de la API con 5 registros reales.
- **Limitaciones:**
  - No agrega tildes: `MARIA` queda "Maria".
  - `O'NEILL` queda "O'neill".
  - Los conectores quedan en mayúscula ("Maria Del Carmen", "De La Cruz"). Falta decidir si pasan a minúscula.

### Conexión con el front

Según el historial del front y su código:

- `mi-personas` es el primer endpoint de este backend que usa el front. La URL sale de `NUXT_PUBLIC_API_URLS_RUMB_BACKEND`
  (`http://localhost:5180` en local).
- **Token:** el front usa un token propio de RUMB, obtenido con el `POST api/auth/login` de Transversal, no el de
  `/auth/legacy-token`. Es el login sin validación de contraseña descrito arriba.
- Falta confirmar en la aplicación real que este backend acepta ese token.
- El front consulta países, geografía, entidades y catálogos **directamente en Transversal**. Por eso nada usaba los tres
  endpoints de `api/catalogos` de este backend, y se eliminaron el mismo 2026-11-22.
- Colombia usa `IdPais` 49; el 48 es un registro duplicado.

### Indicativo telefónico

- No hace falta una tabla nueva: `Maestra.Paises` (SQL Server, base `dbMaestrasUARIV`) ya tiene `Codigo_telefono`, de 5 caracteres.
- `PaisDto` de Transversal no lo expone, y no se ha confirmado que la columna tenga datos.
- Propuesta: exponerlo en `PaisDto`, precargarlo en el front y guardar una copia como texto en
  `DATOS_CONTACTO.INDICATIVO_INTERNACIONAL`, también de 5 caracteres.

---

## 2026-11-22 - Estado real de la base

Consultado en el diccionario de Oracle, solo con lecturas.

> **Corrección:** este historial decía que `USR_RUMB` ya leía `MI_PERSONAS`. No es cierto. La búsqueda funcionó porque desde el
> 2026-11-21 a las 21:43 la conexión local usa un usuario personal, que tiene privilegios `ANY`.

| Tema | Estado |
|---|---|
| Conexión local | Usuario personal con 25 privilegios `ANY`, incluidos `SELECT ANY TABLE` e `INSERT ANY TABLE`. Solo debe usarse en local |
| `USR_RUMB` | Activo, con `SELECT`, `INSERT`, `UPDATE` y `DELETE` sobre 23 tablas de RUMB por sus cuatro roles |
| `USR_RUMB` sobre `MI_PERSONAS` | **Sin permiso.** Con ese usuario, la búsqueda responde 500 |
| `USR_RUMB` sobre `PREGUNTA` | **Sin permiso** |
| Cuota de RUMB | **Resuelta:** ilimitada en `TBS_DATOS`, donde están las 24 tablas |
| Filas | Solo `PREGUNTA` tiene datos (5). Las otras 23 tablas están vacías |
| Guardar la Sección 1 | Sigue respondiendo 500 porque `ParametrosRumb` está en 0. Todavía no se ha probado un INSERT real |

### `RUMB.PREGUNTA` cambió

Se creó el 2026-11-21 a las 00:05, con último cambio de estructura a las 00:32. Ya no corresponde al script
`crear_tabla_pregunta.sql` ni a las 366 filas del Excel.

| Antes (exportación del 20/11) | Ahora |
|---|---|
| `DESCRIPCION` | `DESC_PREGUNTA`, de 1000 caracteres |
| `SUBTITULO` | No existe |
| `NIVEL` | No existe |
| `ID_TIPO_CAMPO` | No existe |

**Efecto en el backend:** la entidad `Pregunta` todavía mapea las columnas anteriores, así que una consulta a esa tabla fallaría con
ORA-00904. Hoy no pasa porque ningún endpoint la usa. Hay que ajustarla cuando se confirme la estructura definitiva.

---

## 2026-11-22 - Eliminación de `api/catalogos`

**Se quitó:**

- `GET api/catalogos/paises`, `GET api/catalogos/geografia/porPadre/{idPadre}/{nivel}` y `GET api/catalogos/porPadre/{idPadre}`.
- `CatalogosController`, `ITransversalService`, `TransversalService`, `ReenvioTokenHandler` y `ConstantesRumb`.
- `ConfigureTransversalService`, el paquete `Microsoft.Extensions.Http`, la sección `TransversalService` de los appsettings y
  `TRANSVERSAL_BASE_URL` de Docker.

**Comprobación:** compila sin errores ni advertencias, las tres rutas responden 404 y Swagger lista solo `mi-personas`, la bandeja,
la consulta, la creación y la Sección 1. El token y las validaciones siguen funcionando.

**Respaldo:** `respaldo_endpoints_catalogos_2026-11-22`, en la carpeta que contiene este backend.

---

## 2026-11-22 - Cambios de la base durante el día

Leído en el diccionario de Oracle, solo con lecturas. Los cambios se hicieron entre las 12:19 y las 16:44, hora de Colombia.

- **Eliminadas:** `PERSONA` y `CATALOGO`.
- **`PER_ID` reemplaza a `ID_PERSONA`** en `DATOS_CONTACTO`, `PERSONA_AFECTADA` y `ROL_PERSONA_SOLICITUD`, sin FK hacia `MI_PERSONAS`.
- **Nueva:** `ESTADO_SOLICITUD`. `LABORES_BUSQUEDA_RESP` se eliminó y se volvió a crear.
- **`OBSERVACION_VALORACION`:** `ID_TIPO_OBS` y `OBS_VALORACION` reemplazan a `ID_TIPO_OBSERVACION` y `OBS`.

**Efecto en el backend:** las entidades EF siguen con el modelo anterior. La bandeja responde 500 (ORA-00942 sobre `RUMB.PERSONA`),
y consultar una solicitud con personas o guardar la Sección 1 no pueden funcionar hasta actualizarlas.

---

## 2026-11-23 - Diagnóstico de la base

Leído a la 01:02, hora de Colombia, con `diagnostico_rumb_2026-11-23.sql`, ejecutado a mano. Los cambios posteriores de ese día están
en las secciones siguientes.

- **Estructura:** 23 tablas, 279 columnas y 23 FK. Solo `PREGUNTA` tenía filas (6).
- **Claves:**
  - 22 tablas usan identity y no hay triggers.
  - `DOCUMENTO_APORTADO_SEQ`, `OBSERVACION_VALORACION_SEQ` y `PERSONA_AFECTADA_SEQ` quedaron sin uso.
  - `ESTADO_SOLICITUD` no tiene identity.
- **EF frente a la base:** coinciden 12 de 22 tablas comunes.
  - Difieren `DANOS_PERCIBIDOS`, `DATOS_CONTACTO`, `ESTADO_ACTUAL`, `LABORES_BUSQUEDA_RESP`, `OBSERVACION_VALORACION`,
    `PERSONA_AFECTADA`, `PREGUNTA`, `ROL_PERSONA_SOLICITUD`, `VALORACION_SOLICITUD` y `VIOLENCIA_SOBREVINIENTE_RESP`.
  - EF mapea `PERSONA`, que no existe, y no mapea `ESTADO_SOLICITUD`.
- **Permisos:** 9 tablas no tienen grants, y `USR_RUMB` no tiene nada fuera de RUMB, ni siquiera `MI_PERSONAS`.
- **Vacíos del modelo:**
  - `DATOS_CONTACTO` no tiene `ID_SOLICITUD`.
  - `DETALLE_DEVOLUCION` no guarda observación por causal.
  - `VALORACION_SOLICITUD` no tiene resultado ni acto administrativo.
  - `DANOS_PERCIBIDOS_UN` solo admite una fila por persona, aunque cada fila es una pregunta.
- **Sin confirmar:** la condición de `CHK_VERIFICA_ENTREVISTA` sobre `CARGO_FUNCIONARIO`. Podría impedir guardar el cargo.

---

## 2026-11-23 - Borradores en Oracle (`3aed930`)

Una solicitud a medio diligenciar no cabe en `SOLICITUD`, que tiene columnas obligatorias. El JSON completo se guarda en
`RUMB.SOLICITUD_BORRADOR` y sus archivos en `RUMB.SOLICITUD_BORRADOR_ARCHIVO`.

| Método | Ruta | Qué hace |
|---|---|---|
| GET | `api/borradores` | Bandeja paginada de los borradores del usuario. |
| GET | `api/borradores/{id}` | Un borrador con su documento. |
| POST | `api/borradores` | Crea el borrador. |
| PUT | `api/borradores/{id}` | Reemplaza el documento y recibe `VersionFila`. |
| DELETE | `api/borradores/{id}` | Elimina el borrador y todos sus archivos. |
| POST | `api/borradores/{id}/archivos` | Sube una firma, huella o soporte. |
| GET | `api/borradores/{id}/archivos/{idArchivo}` | Descarga un archivo. |

- **Usuario:** el Vivanto ID llega como `IdUsuario`, por decisión de Diego. Cada funcionario ve y elimina sus propios borradores.
- **Vigencia:** 7 días desde la última edición. `LimpiezaBorradoresHostedService` revisa cada 60 minutos.
- **Límites (`ParametrosBorradores`):** 2 MB por documento, 5 MB por archivo y 50 archivos por borrador.
- **Transmisión:** nunca parte de un borrador. Se hará con los datos actuales del formulario y todavía no está implementada.
- **Base:** Diego ejecutó `crear_borradores_rumb_2026-11-23.sql`. `acceso_usr_rumb_borradores_2026-11-23.sql` queda para el DBA
  cuando la API use `USR_RUMB`.
- **Comprobación:** compila sin errores ni advertencias y Diego lo probó con su sesión el 2026-11-23.

### Reglas del servicio

- **Almacenamiento:** `DATOS_JSON` es `BLOB` con `IS JSON STRICT`, porque Oracle 19 no tiene tipo JSON. Los archivos se borran en cascada con el borrador.
- **Archivos en el JSON:** van como referencia, `{ "idArchivo": 15, "name": "firmaSolicitante.png", "type": "image/png" }`.
- **`IdUsuario`:** va en la query en GET y DELETE, en el cuerpo en POST y PUT, y en el formulario al subir archivos. Sin él responde 422.
- **Una edición cuenta solo si cambió el contenido** (`JsonNode.DeepEquals`). Sin cambios, no sube la versión ni renueva el vencimiento.
- **Vencidos:** las consultas los ignoran, aunque la limpieza se haya retrasado.
- **Respuestas:** 404 si no existe, venció o es de otro usuario; 409 si cambió `VersionFila`; 413 por tamaño; 422 si `IdsArchivos` trae un archivo ajeno.
- **Tipos de archivo:** imágenes (PNG, JPG, GIF, BMP, WEBP, TIFF), PDF, Word y Excel. El tipo MIME se toma de la extensión.
- **Prueba automática:** 17 casos de validación y lectura contra Oracle, sin insertar filas. El front pasa 394 pruebas, con 2 omitidas.

### Limitaciones

- Como `IdUsuario` viaja como parámetro, quien altere la petición podría consultar o eliminar borradores ajenos. Es temporal y aceptado.
- La columna Funcionario de la tabla de borradores muestra el Vivanto ID, no el nombre.
- Los borradores anteriores del mock no se migraron.

---

## 2026-11-23 - Catálogos para firmas, roles y tipo de solicitud

Creados en `COMPONENTES_VIVANTO.DIST_CATALOGO` de pruebas. Producción no cambió.

| Catálogo | Padre | Opciones |
|---|---|---|
| Rol de personas asociadas a la solicitud | 343 | Declarante 344, Intérprete 345, Apoyo 346, Funcionario 347, Contacto Alterno Declarante 348, Persona Afectada - Caracterizacion Basica 349, Representante Legal 350, Núcleo Familiar 359 |
| Tipo de firma | 351 | Electrónica 352, Física 353, Por foto 354, Huella 355 |
| Tipo de solicitud | 356 | Web 357, Móvil 358 |

El front ya arma estos datos al transmitir (`utils/rumbTransmision.ts`, sin commit). Para usarlos aquí falta:

- Poner `IdTipoSolicitud` = 357 en `ParametrosRumb`.
- Separar `IdRolApoyo`, porque Intérprete, Apoyo y Representante Legal ahora son roles distintos.
- Crear el catálogo de tipos de contacto.
- No ejecutar `catalogos_firmas_rumb_2026-11-23.sql`, que crearía otro catálogo de roles.

---

## 2026-11-23 - Firmas, huellas y documentos aportados (propuesta)

### Qué genera el front

- **Firma:** siempre queda como imagen PNG, ya sea dibujada, capturada con PAD o cargada. La imagen cargada se redibuja en el lienzo
  (`imagenAFirma`), así que **el dato guardado no indica cómo se capturó**. Para usar 352 Electrónica o 354 Por foto, el front tendría que enviarlo.
- **Huella:** se carga como archivo y puede ser **imagen o PDF**, de máximo 2 MB.
- **Soportes:** imágenes, PDF, Word o Excel, de máximo 5 MB cada uno.

### Diseño propuesto

- **`DOCUMENTO_APORTADO`** queda solo para los documentos de la solicitante. No necesita clasificador. Agrega `TIPO_CONTENIDO`.
- **`AUTENTICACION_SOLICITUD`** guarda firmas y huellas:
  - Agrega `ID_SOLICITUD`, `ID_ROL_FIRMANTE` (catálogo 343) y `TIPO_CONTENIDO`.
  - `ID_TIPO_AUTENTICACION` usa el catálogo 351.
  - `ID_PERSONA_SOLICITUD` acepta nulos, solo para el funcionario, que no es una persona de la solicitud.
  - El índice `AUTENTICA_SOL_PER_SOL_UK` se reemplaza: en Oracle, dos filas con `(NULL, tipo)` iguales lo violarían.
  - La nueva regla permite una autenticación activa por solicitud, firmante y tipo.
- **`VERIFICA_PROCED`** agrega `NOM_FUNCIONARIO` y `NUM_DOC_FUNCIONARIO`, junto a `CARGO_FUNCIONARIO`.
- `NOM_DOCUMENTO` pasa a 255 caracteres en las dos tablas, igual que en los borradores.
- **Ninguna tabla guarda el archivo:** solo su referencia (`ID_DOCUMENTO_ARCHIDU`, `URL_DOCUMENTO`). Falta decidir si al transmitir
  van a ARCHIDU o a `api/soportes` de Transversal. Se recomendó ARCHIDU, cuya integración aún no existe.

---

## 2026-11-23 - Anexos: Hechos Declarados (propuesta)

Sigue el patrón de las demás secciones: columnas normales para los valores únicos y una tabla `_RESP` para las opciones múltiples.
En el front son los datos de `secciones.8`.

| Tabla | Contenido |
|---|---|
| `HECHO_DECLARADO` | Una fila por solicitud (`ID_SOLICITUD` único) con los bloques A, B, D, G, H e I |
| `HECHO_DECLARADO_RESP` | Una fila por opción marcada: `ID_PREGUNTA`, `ID_CATALOGO_RESPUESTA` y `DESC_RESPUESTA` para el "Otro, ¿cuál?" |
| `HECHO_MIEMBRO_AFECTADO` | Bloque C: FK a `PERSONA_AFECTADA`. El backend debe validar que la persona sea de la misma solicitud |

Opciones de `HECHO_DECLARADO_RESP` en `DIST_CATALOGO`: entidades de la denuncia (padre 291), violencia intrafamiliar (114), tipo de daño (121),
armamento (142) y mediación (146). El front no limita la longitud de sus textos libres y debe alinearse con estas columnas.

---

## 2026-11-23 - Preguntas de las tablas de respuestas

Archivo vigente: `preguntas_tablas_resp_2026-11-23_v2.xlsx`, con las 13 columnas reales de `RUMB.PREGUNTA`.

**Los Id van de 1 a 156 y ya no coinciden con los de `preguntas.xlsx`.** Se pidió así expresamente; `ID_PADRE` quedó ajustado.

| Tabla destino | Bloque | Filas | `ID_PREGUNTA` de respuesta | Títulos |
|---|---|---|---|---|
| `ESTADO_ACTUAL` | 3 B | 5 | 2-6 | 1 |
| `LABORES_BUSQUEDA_RESP` | 4 B a G | 67 | 8-28, 30-44, 46-54, 56-59, 61-68, 70-79 | 7, 29, 45, 55, 60, 69 |
| `VIOLENCIA_SOBREVINIENTE_RESP` | 5 B y C | 34 | 81-106, 108-115 | 80, 107 |
| `DANOS_PERCIBIDOS` | 5 D | 23 | 118-121, 123-125, 127-132, 134-138, 140-144 | 116, 117, 122, 126, 133, 139 |
| `HECHO_DECLARADO_RESP` | Anexos B, E, F, I y J | 5 | 147, 149, 151, 154, 156 | 145, 148, 150, 152, 155 |

- **Filas de estructura:** además de los títulos, están 146 y 153. Se responden en columnas de `HECHO_DECLARADO`, pero son padres de 147 y 154.
- **No son filas:** los 30 campos "¿Cuál?" y "Entidad a la que acudió". Su texto va en `DESC_RESPUESTA` de la pregunta que los activa.
- **Excepciones de texto:** 27 ("Otras. ¿Cuáles?") y 144 ("Otro - ¿Cuál?") son preguntas sin interruptor; su respuesta va en `DESC_RESPUESTA`.
- **Fuera del archivo:** la Sección 5 A (219 a 223 en `preguntas.xlsx`), porque ninguna tabla la recibe todavía.
- **Sin columna:** los subtítulos, porque `PREGUNTA` ya no tiene `SUBTITULO`.

### Script de carga

`cargar_preguntas_resp_rumb_2026-11-23.sql`:

1. Valida permisos y columnas, y se detiene si alguna tabla de respuestas ya usa las preguntas.
2. Imprime las filas actuales como copia.
3. Reemplaza `UK_PREGUNTAS_PREFIJO` por `UK_PREGUNTAS_SECCION_PREFIJO`, porque B, C, D, E y F se repiten entre secciones.
4. Deja el siguiente `ID_PREGUNTA` en 157.
5. Borra y carga las 156 filas en una sola transacción.

El primer intento se detuvo con **ORA-20006**, el freno previsto mientras `c_reemplazar_uk` estaba en `FALSE`, y no cambió nada. Esa
ejecución confirmó que pasaban las validaciones de permisos, columnas, tablas hijas y `USR_CREA`. Después se dejó en `TRUE`.

---

## 2026-11-23 - Respuestas binarias e `IND_RESPUESTA`

- **Catálogo 360 "Respuestas Binarias":** 361 Sí y 362 No. Leído en Transversal de pruebas.
- **Sus niveles son distintos:** la raíz tiene nivel 0 y las opciones nivel 1; los demás catálogos de RUMB usan 1 y 2.
  `opcionesDeCatalogo` del front filtra `Nivel === 2`, así que con esa función este catálogo llega vacío. No afecta si el front solo
  convierte `true` y `false` a 361 y 362.
- **`IND_RESPUESTA` es `NUMBER(20)` en las tablas `_RESP`.** Lo informó quien hizo el cambio; no se leyó en el diccionario.

| Tipo de respuesta | Valor en `IND_RESPUESTA` | Dónde aplica |
|---|---|---|
| SI/NO | 361 o 362 | `LABORES_BUSQUEDA_RESP`, `VIOLENCIA_SOBREVINIENTE_RESP` y `ESTADO_ACTUAL` |
| Escala de frecuencia | 287 a 290 | `DANOS_PERCIBIDOS` |
| Sí/No/Parcialmente | 283 a 285 | Sección 5 A, que aún no tiene tabla |

**Backend (sin commit):** `LaboresBusquedaResp` y `ViolenciaSobrevinienteResp` tienen `long IndRespuesta`, mapeado a `IND_RESPUESTA NUMBER(20)`.
Compila sin errores ni advertencias, y el modelo EF genera el SQL esperado. No se probó contra Oracle, y ningún endpoint usa todavía estas tablas.

**Falta para poder usarlas:**

- Sus entidades siguen mapeando `ID_CATALOGO_PREGUNTA`, y la columna real es `ID_PREGUNTA`.
- Confirmar si `ESTADO_ACTUAL` y `DANOS_PERCIBIDOS` también pasaron a `NUMBER(20)`. Si siguen en `NUMBER(1)`, no les caben estos ids.
- El front debe enviar 361 o 362 en las preguntas SI/NO de estas tablas, en lugar de `true` o `false`.
- Definir el valor de la pregunta 27 ("Otras. ¿Cuáles?"): no tiene interruptor, pero `IND_RESPUESTA` es obligatorio en `LABORES_BUSQUEDA_RESP`.

---

## 2026-11-24 - Contrato con el front tras los ajustes del 21/11

Revisión por lectura del código; no se levantó la API ni se transmitió a Oracle.

| Dato que envía el front | Validación actual | ¿Encaja? |
|---|---|---|
| Reencuentro (157) y entrega digna (158) | Un solo estado en SI; no cuenta 157 ni 158 | Sí |
| Herencia de la búsqueda (165) | Acepta 283, 284 y 285 | Sí |
| NS/NR en violencias | Acepta 370 | Sí |
| "Otra" de los daños | Acepta 372, texto de hasta 500 | Sí |
| `Discapacidades` con varios id | Lista, una fila de `CARACT_DISCAPACIDAD` por id | Sí |
| Celular de hasta 20 dígitos | `MaxLength(20)` | Sí |
| Departamento y ciudad de otro país en `Desaparecidas` (zona fronteriza) | Sin restricción en el código | Por confirmar en la base |
| Continúan las violencias (167), riesgo (168) y protección (169) | Deben existir, estar activas y ser del bloque 80 o 107 | **Por confirmar:** el front los dedujo |

Si 167, 168 o 169 no existen, la transmisión responde 422 y no guarda nada. Si existen en otro orden, las respuestas quedarían cruzadas
sin aviso. Para confirmarlo:

```sql
SELECT * FROM RUMB.PREGUNTA
WHERE ID_PREGUNTA IN (157, 158, 165, 167, 168, 169)
ORDER BY ID_PREGUNTA;
```

### Catálogos en Transversal de pruebas (2026-11-23)

Sexo (172): 363. Orientación sexual (176): 364 y 365. Identidad de género (184): 366 a 369, y la 188 se llama "Persona no binaria". Las
opciones anteriores no se borraron. Se crearon con `IdUsuarioCreacion = 1`.

### Pendiente

- Varias actividades y varios roles por persona: hoy `ID_ACTIVIDAD_LABOR` e `ID_ROL_COMUNIDAD` guardan uno.
- Correr `ajustes_transmision_rumb_2026-11-24.sql`, si no se ha hecho.
- **Seguridad:** la API Transversal de pruebas aceptó consultas y escrituras con un token vencido. Hay que reportarlo a su responsable.

---

## Scripts de Oracle entregados

No están versionados: quedaron en la carpeta de descargas del equipo de desarrollo.

| Script | Conexión | Estado conocido al 2026-11-23 |
|---|---|---|
| `ajustes_modelo_rumb_2026-11-22.sql` | Usuario personal | Sin ejecutar en el diagnóstico |
| `permisos_rumb_para_dba_2026-11-22.sql` | DBA | Sin ejecutar en el diagnóstico |
| `crear_borradores_rumb_2026-11-23.sql` | Usuario personal | **Ejecutado** |
| `acceso_usr_rumb_borradores_2026-11-23.sql` | DBA | Sin confirmar. Solo hace falta con `USR_RUMB` |
| `catalogos_rol_y_tipo_firma_rumb_2026-11-23.sql` | `COMPONENTES_VIVANTO` | Sus catálogos existen en pruebas, con valores adicionales |
| `catalogos_firmas_rumb_2026-11-23.sql` | `COMPONENTES_VIVANTO` | **No ejecutar:** crearía catálogos duplicados |
| `firmas_y_hechos_rumb_2026-11-23.sql` | Usuario personal | Sin confirmar. Sus comentarios citan los catálogos descartados; los vigentes son 343 y 351 |
| `acceso_usr_rumb_firmas_hechos_2026-11-23.sql` | DBA | Sin confirmar. Va después del anterior |
| `cargar_preguntas_resp_rumb_2026-11-23.sql` | Usuario personal | Sin confirmar |

Para confirmar lo aplicado:

```sql
SELECT table_name FROM all_tables WHERE owner = 'RUMB' AND table_name LIKE 'HECHO%';
SELECT column_name FROM all_tab_columns WHERE owner = 'RUMB' AND table_name = 'AUTENTICACION_SOLICITUD' AND column_name = 'ID_ROL_FIRMANTE';
SELECT COUNT(*), MIN(ID_PREGUNTA), MAX(ID_PREGUNTA) FROM RUMB.PREGUNTA;
SELECT index_name FROM all_indexes WHERE owner = 'RUMB' AND table_name = 'PREGUNTA';
```

---

## Pendientes

- **Confirmar en Oracle** qué scripts de la tabla anterior se aplicaron.
- **Actualizar las entidades EF y la Sección 1 al modelo nuevo:**
  - `PER_ID` en lugar de `RUMB.PERSONA`, y mapear `ESTADO_SOLICITUD`.
  - `Pregunta` con sus columnas reales.
  - `ID_PREGUNTA` en lugar de `ID_CATALOGO_PREGUNTA` en las tablas de respuestas.
  - Firmas y Hechos Declarados, cuando se apliquen sus scripts.
- **Del DBA:**
  - `GRANT SELECT ON RUV_TRANSVERSALES.MI_PERSONAS TO USR_RUMB`, y volver a conectar el backend con ese usuario.
  - Permisos de `USR_RUMB` sobre `PREGUNTA` y sobre las tablas nuevas.
- **De catálogos:**
  - Los ids de `ParametrosRumb`. Ya existen en pruebas tipo de solicitud (Web 357) y roles (padre 343); falta tipos de contacto.
  - Conectar los catálogos de estados de la solicitud, que ya existen en pruebas (padres 308 y 313).
  - Cómo se asigna el tipo de firma (352, 353 o 354) si el front no informa cómo se capturó.
- **Decisiones del equipo:**
  - Qué pasa si la persona no está en `MI_PERSONAS`.
  - Si `ESTADO_ACTUAL` y `DANOS_PERCIBIDOS` también pasaron `IND_RESPUESTA` a `NUMBER(20)`, como las tablas `_RESP`.
  - Qué valor lleva `IND_RESPUESTA` en la pregunta 27 ("Otras. ¿Cuáles?"), que no tiene interruptor.
  - `DESC_RESPUESTA` es de 200 bytes, y el front no limita esos textos.
  - Si las secciones 4 y 5 cuelgan de la fila `PERSONA_AFECTADA` de la solicitante.
  - Dónde se guardan la Sección 5 A y `continuaBusqueda` (4 A).
  - Si los archivos van a ARCHIDU o a `api/soportes` de Transversal.
  - Si se confirma la propuesta de envío.
  - La estructura definitiva de `PREGUNTA`, para ajustar la entidad y completar las preguntas que no son de tablas de respuestas.
  - Si los conectores de los nombres van en minúscula.
  - Si se expone `Codigo_telefono` en `PaisDto`.
- **Seguridad:**
  - Cerrar o validar el login de Transversal.
  - Cambiar la clave de firma y sacarla de git.
  - Llevar `vivanto_user_id` al token, para que `IdUsuario` no se pueda alterar.
- **Endpoints:**
  - Sección 2 (personas), secciones 3 a 7 y Anexos.
  - Firmas y soportes de la solicitud transmitida.
  - Transmitir, que depende del estado y debe recibir el tipo de solicitud, los roles y los tipos de firma. No parte de un borrador.
  - Valoración y Devoluciones.
- **Corrección de los defectos del modelo** listados arriba.
- **Lo demás está en [Pendientes del README](../README.md#pendientes).**

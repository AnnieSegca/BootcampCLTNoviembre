# BootcampCLTNoviembre - Minimal API con Clean Architecture, CQRS y Kubernetes

Este repositorio corresponde al proyecto desarrollado en el bootcamp de **ASP.NET Core**. Implementa una Web API para el dominio de **Productos** (`Products.Cqrs`) estructurada bajo **Clean Architecture** y patrón **CQRS**, contenerizada con **Docker**, desplegada en **Kubernetes** mediante **Helm**, con observabilidad en **Seq** y automatizada con **CI/CD** en **GitHub Actions**.
El proyecto parte de un repositorio base proporcionado en clase y contiene las implementaciones, modelos y controladores desarrollados durante el bootcamp.

## Tecnologías y herramientas utilizadas

- **Framework y Arquitectura:** .NET 10, ASP.NET Core Minimal API, Clean Architecture, CQRS
- **Lenguaje:** C#
- **Documentación y pruebas de API:** OpenAPI & Scalar (`Scalar.AspNetCore`), además de validación de plantillas Helm (`helm lint` / `helm template`) y pruebas HTTP (*smoke tests*) automatizadas sobre los endpoints desplegados
- **Contenedores y Orquestación:** Docker (multi-stage), Kubernetes (Minikube), Helm
- **Observabilidad:** Seq (logs estructurados)
- **CI/CD:** GitHub Actions (`ci` en nube y `cd` con runner self-hosted)
- **Entorno de desarrollo:** Visual Studio

## Estructura del proyecto

- **`.github/workflows/ci-cd.yml`**: Pipeline automatizado de compilación, validación de Helm, publicación en Docker Hub y despliegue en Kubernetes.
- **`Products.Cqrs/Products.Cqrs/`**: Solución principal del proyecto (`Products.Cqrs.slnx`):
  - **`src/`**: Capas de Clean Architecture (Dominio, Aplicación, Infraestructura y Presentación/API).
  - **`database/`**: Scripts e inicialización de base de datos.
  - **`helm/bootcamp-api/`**: Chart de Helm (`Deployment`, `Service`, `ConfigMap`, `Secret` y `values.yaml`).
  - **`k8s/seq/`**: Manifiestos de Kubernetes para el despliegue de Seq.
  - **`Dockerfile`**: Construcción multi-stage de la imagen de la API.

## Cómo ejecutar el proyecto localmente

1. Clona este repositorio en tu máquina local.
2. Abre la solución `Products.Cqrs/Products.Cqrs/Products.Cqrs.slnx` con **Visual Studio** (o ejecuta `dotnet run` desde la carpeta del proyecto API).
3. Restaura los paquetes NuGet si es necesario y ejecuta la aplicación (**F5**).
4. Accede a la interfaz de **Scalar** en tu navegador (por ejemplo, `http://localhost:9090/scalar/` según el puerto configurado o expuesto) para explorar y probar los endpoints disponibles.
5. Para despliegue en Kubernetes local con Helm y Seq, consulta los manifiestos en `Products.Cqrs/Products.Cqrs/helm/bootcamp-api` y `Products.Cqrs/Products.Cqrs/k8s/seq`.
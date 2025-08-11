# Rinha de Backend 2025

This is a backend application for processing payments. The application is built using Go and is containerized using Docker.

## Technologies Used

- Go
- Docker
- Gorilla Mux
- Prometheus

## Running the Application

1. Clone the repository:
   ```sh
   git clone https://github.com/gianaugusto/rinha-de-backend-2025
   cd rinha-de-backend-2025
   ```

2. Build the Docker image:
   ```sh
   docker build -t rinha-de-backend-2025 .
   ```

3. Run the Docker container:
   ```sh
   docker run -p 9999:9999 rinha-de-backend-2025
   ```

4. The application will be available at `http://localhost:9999`.

## Endpoints

- `POST /payments`: Receives payment requests and forwards them to the appropriate payment processor.
- `GET /payments-summary`: Returns a summary of processed payments.
- `GET /metrics`: Returns Prometheus metrics.

## Docker Compose

To run the application with Docker Compose, use the following command:
```sh
docker-compose up
```

This will start the application and expose it on port 9999.

FROM golang:1.24.5-alpine

WORKDIR /app

COPY go.mod go.sum ./
RUN go mod download

COPY . .

RUN go build -o main ./cmd/rinha-de-backend-2025

ENV PAYMENT_PROCESSOR_URL_DEFAULT=http://payment-processor-default:8080
ENV PAYMENT_PROCESSOR_URL_FALLBACK=http://payment-processor-fallback:8080

CMD ["./main"]

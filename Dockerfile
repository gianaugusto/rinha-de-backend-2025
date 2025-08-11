FROM golang:1.24.5 AS builder

WORKDIR /app
COPY . .

RUN CGO_ENABLED=0 GOOS=linux GOARCH=amd64 go build -ldflags="-s -w" -o main .

FROM gcr.io/distroless/static
COPY --from=builder /app/main /
ENTRYPOINT ["/main"]

package main

import (
	"log"
	"net/http"
	"os"
	"rinha-de-backend-2025/internal/payment"
)

func main() {
	port := os.Getenv("PORT")
	if port == "" {
		port = "9999"
	}

	http.HandleFunc("/payments", payment.HandlePayment)
	http.HandleFunc("/payments-summary", payment.HandlePaymentSummary)

	log.Printf("Starting server on port %s\n", port)
	if err := http.ListenAndServe(":"+port, nil); err != nil {
		log.Fatalf("Failed to start server: %v", err)
	}
}

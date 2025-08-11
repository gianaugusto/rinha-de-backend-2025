package main

import (
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"os"
	"sync"
	"time"

	"github.com/prometheus/client_golang/prometheus"
	"github.com/prometheus/client_golang/prometheus/promhttp"
	"github.com/rs/zerolog"
	"github.com/sony/gobreaker"
)

var (
	// In-memory storage for totals
	totals = struct {
		Default float64
		Fallback float64
		Profit float64
		sync.RWMutex
	}{}

	// Circuit breaker for default processor
	cb = gobreaker.NewCircuitBreaker(gobreaker.Settings{})

	// Prometheus metrics
	totalProcessadoDefault = prometheus.NewGauge(prometheus.GaugeOpts{
		Name: "total_processado_default",
		Help: "Total processed by default processor",
	})
	totalProcessadoFallback = prometheus.NewGauge(prometheus.GaugeOpts{
		Name: "total_processado_fallback",
		Help: "Total processed by fallback processor",
	})
	profit = prometheus.NewGauge(prometheus.GaugeOpts{
		Name: "profit",
		Help: "Total profit",
	})

	// Logger
	logger = zerolog.New(zerolog.ConsoleWriter{Out: os.Stdout}).With().Timestamp().Logger()
)

func init() {
	// Register Prometheus metrics
	prometheus.MustRegister(totalProcessadoDefault, totalProcessadoFallback, profit)
}

func main() {
	// Start health check goroutine
	go healthCheck()

	// Start HTTP server
	http.HandleFunc("/payments", handlePayments)
	http.HandleFunc("/payments-summary", handlePaymentsSummary)
	http.Handle("/metrics", promhttp.Handler())

	logger.Info().Msg("Starting server on :8080")
	log.Fatal(http.ListenAndServe(":8080", nil))
}

func handlePayments(w http.ResponseWriter, r *http.Request) {
	var req struct {
		CorrelationID string  `json:"correlationId"`
		Valor         float64 `json:"valor"`
	}

	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
		return
	}

	// Try default processor
	if err := processPayment(req.Valor, "default"); err != nil {
		// Fallback to fallback processor
		if err := processPayment(req.Valor, "fallback"); err != nil {
			http.Error(w, "Both processors failed", http.StatusInternalServerError)
			return
		}
	}

	w.WriteHeader(http.StatusOK)
}

func handlePaymentsSummary(w http.ResponseWriter, r *http.Request) {
	totals.RLock()
	defer totals.RUnlock()

	response := struct {
		TotalProcessadoDefault float64 `json:"totalProcessadoDefault"`
		TotalProcessadoFallback float64 `json:"totalProcessadoFallback"`
		Lucro                  float64 `json:"lucro"`
	}{
		TotalProcessadoDefault: totals.Default,
		TotalProcessadoFallback: totals.Fallback,
		Lucro: totals.Profit,
	}

	w.Header().Set("Content-Type", "application/json")
	json.NewEncoder(w).Encode(response)
}

func processPayment(valor float64, processor string) error {
	// Simulate processing
	time.Sleep(100 * time.Millisecond)

	// Update totals
	totals.Lock()
	defer totals.Unlock()

	switch processor {
	case "default":
		totals.Default += valor
		totals.Profit += valor * 2
		totalProcessadoDefault.Set(totals.Default)
		profit.Set(totals.Profit)
	case "fallback":
		totals.Fallback += valor
		totals.Profit += valor * 1.5
		totalProcessadoFallback.Set(totals.Fallback)
		profit.Set(totals.Profit)
	default:
		return fmt.Errorf("unknown processor: %s", processor)
	}

	return nil
}

func healthCheck() {
	ticker := time.NewTicker(5 * time.Second)
	defer ticker.Stop()

	for range ticker.C {
		// Check default processor
		if err := checkProcessor("default"); err != nil {
			logger.Warn().Err(err).Msg("Default processor is down, using fallback")
			// Implement fallback logic here
		}

		// Check fallback processor
		if err := checkProcessor("fallback"); err != nil {
			logger.Warn().Err(err).Msg("Fallback processor is down")
			// Implement fallback logic here
		}
	}
}

func checkProcessor(processor string) error {
	// Simulate health check
	time.Sleep(100 * time.Millisecond)

	// Return error to simulate failure
	return fmt.Errorf("processor %s is down", processor)
}

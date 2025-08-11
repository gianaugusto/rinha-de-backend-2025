package payment

import (
	"encoding/json"
	"net/http"
)

type PaymentSummary struct {
	Default struct {
		TotalRequests int     `json:"totalRequests"`
		TotalAmount   float64 `json:"totalAmount"`
	} `json:"default"`
	Fallback struct {
		TotalRequests int     `json:"totalRequests"`
		TotalAmount   float64 `json:"totalAmount"`
	} `json:"fallback"`
}

func HandlePaymentSummary(w http.ResponseWriter, r *http.Request) {
	paymentStore.RLock()
	defer paymentStore.RUnlock()

	summary := PaymentSummary{
		Default: struct {
			TotalRequests int     `json:"totalRequests"`
			TotalAmount   float64 `json:"totalAmount"`
		}{
			TotalRequests: paymentStore.TotalRequests,
			TotalAmount:   paymentStore.TotalAmount,
		},
		Fallback: struct {
			TotalRequests int     `json:"totalRequests"`
			TotalAmount   float64 `json:"totalAmount"`
		}{
			TotalRequests: 0,
			TotalAmount:   0,
		},
	}
	w.WriteHeader(http.StatusOK)
	if err := json.NewEncoder(w).Encode(summary); err != nil {
		http.Error(w, "Failed to encode response: "+err.Error(), http.StatusInternalServerError)
	}
}

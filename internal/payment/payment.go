package payment

import (
	"bytes"
	"encoding/json"
	"fmt"
	"net/http"
)

type PaymentRequest struct {
	CorrelationID string  `json:"correlationId"`
	Amount        float64 `json:"amount"`
}

type PaymentResponse struct {
	Message string `json:"message"`
}

func processPayment(url string, req PaymentRequest) (PaymentResponse, error) {
	var resp PaymentResponse
	payload, err := json.Marshal(req)
	if err != nil {
		return resp, err
	}

	respBody, err := http.Post(url, "application/json", bytes.NewBuffer(payload))
	if err != nil {
		return resp, err
	}
	defer respBody.Body.Close()

	if respBody.StatusCode != http.StatusOK {
		return resp, fmt.Errorf("payment processor returned status code: %d", respBody.StatusCode)
	}

	if err := json.NewDecoder(respBody.Body).Decode(&resp); err != nil {
		return resp, err
	}

	return resp, nil
}

func HandlePayment(w http.ResponseWriter, r *http.Request) {
	var req PaymentRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		http.Error(w, "Invalid request payload: "+err.Error(), http.StatusBadRequest)
		return
	}

	// Validate request
	if req.CorrelationID == "" {
		http.Error(w, "CorrelationID is required", http.StatusBadRequest)
		return
	}
	if req.Amount <= 0 {
		http.Error(w, "Amount must be greater than zero", http.StatusBadRequest)
		return
	}

	// Process payment using default processor
	var resp PaymentResponse
	var err error
	if defaultPaymentProcessorURL != "" {
		resp, err = processPayment(defaultPaymentProcessorURL, req)
		if err == nil {
			// Payment processed successfully
			paymentStore.Lock()
			paymentStore.TotalRequests++
			paymentStore.TotalAmount += req.Amount
			paymentStore.Unlock()

			w.WriteHeader(http.StatusOK)
			if err := json.NewEncoder(w).Encode(resp); err != nil {
				http.Error(w, "Failed to encode response: "+err.Error(), http.StatusInternalServerError)
			}
			return
		}
	}

	// Fallback to fallback processor if default fails
	if fallbackPaymentProcessorURL != "" {
		resp, err = processPayment(fallbackPaymentProcessorURL, req)
		if err == nil {
			// Payment processed successfully
			paymentStore.Lock()
			paymentStore.TotalRequests++
			paymentStore.TotalAmount += req.Amount
			paymentStore.Unlock()

			w.WriteHeader(http.StatusOK)
			if err := json.NewEncoder(w).Encode(resp); err != nil {
				http.Error(w, "Failed to encode response: "+err.Error(), http.StatusInternalServerError)
			}
			return
		}
	}

	// If both processors fail
	http.Error(w, "Failed to process payment: "+err.Error(), http.StatusInternalServerError)
}

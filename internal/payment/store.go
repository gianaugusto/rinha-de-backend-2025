package payment

import (
	"os"
	"sync"
)

var (
	paymentStore = struct {
		sync.RWMutex
		TotalRequests int
		TotalAmount   float64
	}{}

	defaultPaymentProcessorURL = os.Getenv("PAYMENT_PROCESSOR_URL_DEFAULT")
	fallbackPaymentProcessorURL = os.Getenv("PAYMENT_PROCESSOR_URL_FALLBACK")
)

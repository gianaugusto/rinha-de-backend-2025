CREATE TABLE payments (
    id SERIAL PRIMARY KEY,
    correlation_id UUID NOT NULL,
    amount DECIMAL(10, 2) NOT NULL,
    requested_at TIMESTAMP WITH TIME ZONE NOT NULL
);

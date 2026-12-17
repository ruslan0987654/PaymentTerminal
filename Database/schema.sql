-- PayPoint educational payment terminal database
CREATE TABLE IF NOT EXISTS users (
    user_id BIGSERIAL PRIMARY KEY,
    first_name VARCHAR(80) NOT NULL,
    last_name VARCHAR(80) NOT NULL,
    phone VARCHAR(30) NOT NULL UNIQUE,
    email TEXT NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS categories (
    category_id BIGSERIAL PRIMARY KEY,
    category_code VARCHAR(30) NOT NULL UNIQUE,
    category_name VARCHAR(100) NOT NULL,
    accent_color VARCHAR(20) NOT NULL,
    icon_name VARCHAR(40)
);

CREATE TABLE IF NOT EXISTS services (
    service_id BIGSERIAL PRIMARY KEY,
    category_id BIGINT NOT NULL REFERENCES categories(category_id),
    service_name VARCHAR(120) NOT NULL,
    service_type VARCHAR(40) NOT NULL UNIQUE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS bank_cards (
    card_id BIGSERIAL PRIMARY KEY,
    user_id BIGINT NOT NULL REFERENCES users(user_id),
    card_number CHAR(16) NOT NULL UNIQUE CHECK (card_number ~ '^[0-9]{16}$'),
    balance NUMERIC(14,2) NOT NULL DEFAULT 0 CHECK (balance >= 0),
    expires DATE NOT NULL DEFAULT (CURRENT_DATE + INTERVAL '3 years'),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS operators (
    operator_id BIGSERIAL PRIMARY KEY,
    operator_name VARCHAR(60) NOT NULL UNIQUE,
    is_active BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS operator_prefixes (
    prefix_id BIGSERIAL PRIMARY KEY,
    operator_id BIGINT NOT NULL REFERENCES operators(operator_id) ON DELETE CASCADE,
    prefix VARCHAR(8) NOT NULL,
    UNIQUE(operator_id,prefix)
);

CREATE TABLE IF NOT EXISTS providers (
    provider_id BIGSERIAL PRIMARY KEY,
    provider_name VARCHAR(100) NOT NULL UNIQUE,
    provider_type VARCHAR(30) NOT NULL CHECK(provider_type IN ('INTERNET','TV'))
);

CREATE TABLE IF NOT EXISTS service_accounts (
    account_id BIGSERIAL PRIMARY KEY,
    user_id BIGINT REFERENCES users(user_id),
    service_id BIGINT NOT NULL REFERENCES services(service_id),
    account_number VARCHAR(50) NOT NULL,
    account_holder VARCHAR(150),
    debt NUMERIC(14,2) NOT NULL DEFAULT 0 CHECK(debt >= 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE(service_id,account_number)
);

CREATE TABLE IF NOT EXISTS service_fees (
    fee_id BIGSERIAL PRIMARY KEY,
    service_id BIGINT NOT NULL UNIQUE REFERENCES services(service_id) ON DELETE CASCADE,
    rate NUMERIC(7,5) NOT NULL DEFAULT 0 CHECK(rate >= 0),
    fixed_amount NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK(fixed_amount >= 0)
);

CREATE TABLE IF NOT EXISTS terminal_balance (
    terminal_balance_id BIGSERIAL PRIMARY KEY,
    balance NUMERIC(16,2) NOT NULL DEFAULT 0 CHECK(balance >= 0),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS terminal_cash (
    cash_id BIGSERIAL PRIMARY KEY,
    denomination NUMERIC(8,2) NOT NULL UNIQUE,
    quantity INTEGER NOT NULL DEFAULT 0 CHECK(quantity >= 0),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS transactions (
    transaction_id BIGSERIAL PRIMARY KEY,
    service_id BIGINT REFERENCES services(service_id),
    user_id BIGINT NOT NULL REFERENCES users(user_id),
    receiver_user_id BIGINT REFERENCES users(user_id),
    amount NUMERIC(14,2) NOT NULL CHECK(amount > 0),
    commission NUMERIC(14,2) NOT NULL DEFAULT 0 CHECK(commission >= 0),
    total_amount NUMERIC(14,2) NOT NULL CHECK(total_amount >= amount),
    status VARCHAR(20) NOT NULL CHECK(status IN ('SUCCESS','FAILED','CANCELLED','PENDING')),
    transaction_reference VARCHAR(40) NOT NULL UNIQUE,
    payment_method VARCHAR(60),
    source_reference VARCHAR(80),
    target_reference VARCHAR(80),
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE IF NOT EXISTS cash_deposits (
    cash_deposit_id BIGSERIAL PRIMARY KEY,
    transaction_id BIGINT NOT NULL REFERENCES transactions(transaction_id),
    received_amount NUMERIC(14,2) NOT NULL CHECK(received_amount >= 0),
    change_amount NUMERIC(14,2) NOT NULL DEFAULT 0 CHECK(change_amount >= 0)
);

CREATE INDEX IF NOT EXISTS ix_transactions_created ON transactions(created_at DESC);
CREATE INDEX IF NOT EXISTS ix_transactions_service ON transactions(service_id);
CREATE INDEX IF NOT EXISTS ix_accounts_number ON service_accounts(account_number);
CREATE INDEX IF NOT EXISTS ix_cards_number ON bank_cards(card_number);

CREATE TABLE IF NOT EXISTS transaction_details (transaction_id BIGINT PRIMARY KEY REFERENCES transactions(transaction_id), sender_card_id BIGINT REFERENCES bank_cards(card_id), receiver_card_id BIGINT REFERENCES bank_cards(card_id));
CREATE INDEX IF NOT EXISTS ix_transactions_user ON transactions(user_id);
CREATE INDEX IF NOT EXISTS ix_transactions_receiver ON transactions(receiver_user_id);

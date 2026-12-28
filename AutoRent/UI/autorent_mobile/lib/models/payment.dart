class PaymentCheckout {
  int? reservationId;
  String? orderId;
  String? approveUrl;
  double? amount;
  String? currency;
  String? status;

  PaymentCheckout({
    this.reservationId,
    this.orderId,
    this.approveUrl,
    this.amount,
    this.currency,
    this.status,
  });

  factory PaymentCheckout.fromJson(Map<String, dynamic> json) {
    return PaymentCheckout(
      reservationId: json['reservationId'] as int?,
      orderId: json['orderId'] as String?,
      approveUrl: json['approveUrl'] as String?,
      amount: (json['amount'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
      status: json['status'] as String?,
    );
  }
}

class PaymentResult {
  int? id;
  int? reservationId;
  double? amount;
  String? currency;
  String? status;
  bool? isPaid;

  PaymentResult({
    this.id,
    this.reservationId,
    this.amount,
    this.currency,
    this.status,
    this.isPaid,
  });

  factory PaymentResult.fromJson(Map<String, dynamic> json) {
    return PaymentResult(
      id: json['id'] as int?,
      reservationId: json['reservationId'] as int?,
      amount: (json['amount'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
      status: json['status'] as String?,
      isPaid: json['isPaid'] as bool? ?? false,
    );
  }
}

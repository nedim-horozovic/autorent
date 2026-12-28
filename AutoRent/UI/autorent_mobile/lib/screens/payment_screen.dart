import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/providers/payment_provider.dart';
import 'package:autorent_mobile/providers/reservation_provider.dart';
import 'package:autorent_mobile/screens/paypal_checkout_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class PaymentScreen extends StatefulWidget {
  const PaymentScreen({super.key, required this.reservationId});

  final int reservationId;

  @override
  State<PaymentScreen> createState() => _PaymentScreenState();
}

class _PaymentScreenState extends State<PaymentScreen> {
  Reservation? _reservation;
  bool _loading = true;
  bool _paying = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final reservation =
          await context.read<ReservationProvider>().getById(widget.reservationId);
      if (!mounted) return;
      setState(() {
        _reservation = reservation;
        _loading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _loading = false;
        _error = e.toString();
      });
    }
  }

  Future<void> _pay() async {
    final reservation = _reservation;
    if (reservation?.id == null) return;

    setState(() {
      _paying = true;
      _error = null;
    });

    try {
      final checkout =
          await context.read<PaymentProvider>().create(reservation!.id!);
      if (!mounted) return;
      if (checkout.approveUrl == null || checkout.approveUrl!.isEmpty) {
        throw Exception('PayPal did not return an approval link.');
      }

      final paid = await Navigator.of(context).push<bool>(
        MaterialPageRoute(
          builder: (context) => PayPalCheckoutScreen(checkout: checkout),
        ),
      );
      if (!mounted) return;
      await _load();
      if (!mounted) return;
      if (paid == true && _reservation?.isPaid != true) {
        setState(() {
          _error = 'The server did not confirm this payment.';
        });
      }
    } catch (e) {
      if (!mounted) return;
      setState(() => _error = e.toString());
    } finally {
      if (mounted) {
        setState(() => _paying = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final reservation = _reservation;
    final canPay = reservation?.status == 'Confirmed' &&
        reservation?.isPaid != true &&
        !_paying;

    return Scaffold(
      appBar: AppBar(title: const Text('Payment')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : reservation == null
              ? Center(child: Text(_error ?? 'Reservation was not found.'))
              : ListView(
                  padding: const EdgeInsets.all(16),
                  children: [
                    Text(
                      reservation.vehicleName ?? '',
                      style: Theme.of(context)
                          .textTheme
                          .headlineSmall
                          ?.copyWith(fontWeight: FontWeight.bold),
                    ),
                    const SizedBox(height: 12),
                    _row('Status', reservation.status),
                    _row('Payment', reservation.isPaid == true ? 'Paid' : 'Unpaid'),
                    _row(
                      'Total',
                      '${reservation.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
                    ),
                    if (_error != null) ...[
                      const SizedBox(height: 8),
                      Text(_error!, style: const TextStyle(color: Colors.red)),
                    ],
                    if (canPay) ...[
                      const SizedBox(height: 16),
                      FilledButton(
                        onPressed: _pay,
                        child: Text(_paying ? 'Opening PayPal...' : 'Pay with PayPal'),
                      ),
                    ],
                  ],
                ),
    );
  }

  Widget _row(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 110,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.w600),
            ),
          ),
          Expanded(child: Text(value == null || value.isEmpty ? '-' : value)),
        ],
      ),
    );
  }
}

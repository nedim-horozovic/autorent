import 'package:autorent_mobile/models/damage_report.dart';
import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/providers/damage_report_provider.dart';
import 'package:autorent_mobile/providers/reservation_provider.dart';
import 'package:autorent_mobile/screens/damage_report_details_screen.dart';
import 'package:autorent_mobile/screens/damage_report_form_screen.dart';
import 'package:autorent_mobile/models/review.dart';
import 'package:autorent_mobile/providers/review_provider.dart';
import 'package:autorent_mobile/screens/payment_screen.dart';
import 'package:autorent_mobile/screens/review_form_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ReservationDetailsScreen extends StatefulWidget {
  const ReservationDetailsScreen({super.key, required this.reservationId});

  final int reservationId;

  @override
  State<ReservationDetailsScreen> createState() =>
      _ReservationDetailsScreenState();
}

class _ReservationDetailsScreenState extends State<ReservationDetailsScreen> {
  Reservation? _reservation;
  List<DamageReport> _reports = [];
  bool _canReview = false;
  bool _loading = true;
  bool _cancelling = false;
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
      final reservationProvider = context.read<ReservationProvider>();
      final reportProvider = context.read<DamageReportProvider>();
      final reviewProvider = context.read<ReviewProvider>();
      final reservation = await reservationProvider.getById(widget.reservationId);
      final reports = await reportProvider.getMine();
      final eligible = await reviewProvider.getEligible();
      if (!mounted) return;
      setState(() {
        _reservation = reservation;
        _reports = reports
            .where((report) => report.reservationId == widget.reservationId)
            .toList();
        _canReview = eligible.any(
          (item) => item.reservationId == widget.reservationId,
        );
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

  Future<void> _openPayment() async {
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => PaymentScreen(
          reservationId: widget.reservationId,
        ),
      ),
    );
    await _load();
  }

  Future<void> _cancel() async {
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Cancel reservation'),
        content: const Text('Cancel this reservation request?'),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, false),
            child: const Text('Back'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(dialogContext, true),
            child: const Text('Cancel reservation'),
          ),
        ],
      ),
    );
    if (confirmed != true || !mounted) return;

    setState(() => _cancelling = true);
    try {
      final reservation =
          await context.read<ReservationProvider>().cancel(widget.reservationId);
      if (!mounted) return;
      setState(() {
        _reservation = reservation;
        _cancelling = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _cancelling = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final reservation = _reservation;
    final canCancel =
        reservation?.status == 'Pending' || reservation?.status == 'Confirmed';
    final canReport =
        reservation?.status == 'Active' || reservation?.status == 'Completed';

    return Scaffold(
      appBar: AppBar(title: const Text('Reservation details')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : reservation == null
                  ? const Center(child: Text('Reservation was not found.'))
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
                        _row(
                          'Payment',
                          reservation.isPaid == true ? 'Paid' : 'Unpaid',
                        ),
                        _row('Pickup', _formatDateTime(reservation.startAt)),
                        _row('Return', _formatDateTime(reservation.endAt)),
                        _row('Location', reservation.pickupLocationName),
                        _row(
                          'Daily price',
                          '${reservation.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
                        ),
                        _row('Rental days', reservation.rentalDays?.toString()),
                        _row(
                          'Total',
                          '${reservation.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
                        ),
                        if (reservation.status == 'Pending') ...[
                          const SizedBox(height: 8),
                          const Text(
                            'Payment is available after the reservation is confirmed.',
                          ),
                        ],
                        if (reservation.status == 'Confirmed' &&
                            reservation.isPaid != true) ...[
                          const SizedBox(height: 12),
                          FilledButton(
                            onPressed: _openPayment,
                            child: const Text('Pay with PayPal'),
                          ),
                        ],
                        if (canCancel) ...[
                          const SizedBox(height: 12),
                          OutlinedButton(
                            onPressed: _cancelling ? null : _cancel,
                            child: Text(
                              _cancelling ? 'Cancelling...' : 'Cancel reservation',
                            ),
                          ),
                        ],
                        if (_canReview) ...[
                          const SizedBox(height: 12),
                          OutlinedButton(
                            onPressed: () async {
                              await Navigator.of(context).push(
                                MaterialPageRoute(
                                  builder: (context) => ReviewFormScreen(
                                    eligible: ReviewEligible(
                                      reservationId: reservation.id,
                                      vehicleId: reservation.vehicleId,
                                      vehicleName: reservation.vehicleName,
                                      endAt: reservation.endAt,
                                    ),
                                  ),
                                ),
                              );
                              await _load();
                            },
                            child: const Text('Leave review'),
                          ),
                        ],
                        if (canReport) ...[
                          const SizedBox(height: 12),
                          OutlinedButton(
                            onPressed: () async {
                              await Navigator.of(context).push(
                                MaterialPageRoute(
                                  builder: (context) => DamageReportFormScreen(
                                    reservation: reservation,
                                  ),
                                ),
                              );
                              await _load();
                            },
                            child: const Text('Report a problem'),
                          ),
                        ],
                        if (_reports.isNotEmpty) ...[
                          const SizedBox(height: 24),
                          Text(
                            'Damage reports',
                            style: Theme.of(context)
                                .textTheme
                                .titleMedium
                                ?.copyWith(fontWeight: FontWeight.bold),
                          ),
                          const SizedBox(height: 8),
                          ..._reports.map(
                            (report) => ListTile(
                              contentPadding: EdgeInsets.zero,
                              title: Text(report.type ?? 'Report'),
                              subtitle: Text(report.status ?? ''),
                              trailing: const Icon(Icons.chevron_right),
                              onTap: report.id == null
                                  ? null
                                  : () async {
                                      await Navigator.of(context).push(
                                        MaterialPageRoute(
                                          builder: (context) =>
                                              DamageReportDetailsScreen(
                                            reportId: report.id!,
                                          ),
                                        ),
                                      );
                                      await _load();
                                    },
                            ),
                          ),
                        ],
                        const SizedBox(height: 24),
                        Text(
                          'Status history',
                          style: Theme.of(context)
                              .textTheme
                              .titleMedium
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 8),
                        ...(reservation.statusHistory ?? []).map(
                          (item) => Padding(
                            padding: const EdgeInsets.only(bottom: 8),
                            child: Text(
                              '${_formatDateTime(item.changedAt)}  ${item.fromStatus ?? '-'} -> ${item.toStatus ?? '-'}'
                              '${item.reason == null || item.reason!.isEmpty ? '' : '\n${item.reason}'}',
                            ),
                          ),
                        ),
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

String _formatDateTime(String? value) {
  if (value == null || value.isEmpty) return '-';
  final parsed = DateTime.tryParse(value);
  if (parsed == null) return value;
  final local = parsed.toLocal();
  final date =
      '${local.year.toString().padLeft(4, '0')}-${local.month.toString().padLeft(2, '0')}-${local.day.toString().padLeft(2, '0')}';
  final hour = local.hour.toString().padLeft(2, '0');
  final minute = local.minute.toString().padLeft(2, '0');
  return '$date $hour:$minute';
}

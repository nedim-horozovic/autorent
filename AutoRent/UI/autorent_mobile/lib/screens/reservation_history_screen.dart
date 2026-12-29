import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/providers/reservation_provider.dart';
import 'package:autorent_mobile/screens/damage_report_form_screen.dart';
import 'package:autorent_mobile/screens/reservation_details_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ReservationHistoryScreen extends StatefulWidget {
  const ReservationHistoryScreen({super.key});

  @override
  State<ReservationHistoryScreen> createState() =>
      _ReservationHistoryScreenState();
}

class _ReservationHistoryScreenState extends State<ReservationHistoryScreen> {
  List<Reservation> _reservations = [];
  bool _loading = true;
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
      final reservations = await context.read<ReservationProvider>().getMine();
      if (!mounted) return;
      setState(() {
        _reservations = reservations;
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

  Future<void> _openDetails(Reservation reservation) async {
    if (reservation.id == null) return;
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => ReservationDetailsScreen(
          reservationId: reservation.id!,
        ),
      ),
    );
    await _load();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('My reservations')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : _reservations.isEmpty
                  ? const Center(child: Text('No reservations yet'))
                  : RefreshIndicator(
                      onRefresh: _load,
                      child: ListView.builder(
                        padding: const EdgeInsets.all(16),
                        itemCount: _reservations.length,
                        itemBuilder: (context, index) {
                          final reservation = _reservations[index];
                          final canReport = reservation.status == 'Active' ||
                              reservation.status == 'Completed';
                          return Card(
                            child: Column(
                              children: [
                                ListTile(
                                  title: Text(reservation.vehicleName ?? ''),
                                  subtitle: Text(
                                    '${_formatDateTime(reservation.startAt)} - ${_formatDateTime(reservation.endAt)}\n'
                                    '${reservation.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
                                  ),
                                  isThreeLine: true,
                                  trailing: Text(
                                    reservation.isPaid == true
                                        ? 'Paid'
                                        : (reservation.status ?? ''),
                                  ),
                                  onTap: () => _openDetails(reservation),
                                ),
                                if (canReport)
                                  Align(
                                    alignment: Alignment.centerRight,
                                    child: TextButton(
                                      onPressed: () async {
                                        await Navigator.of(context).push(
                                          MaterialPageRoute(
                                            builder: (context) =>
                                                DamageReportFormScreen(
                                              reservation: reservation,
                                            ),
                                          ),
                                        );
                                        await _load();
                                      },
                                      child: const Text('Report issue'),
                                    ),
                                  ),
                              ],
                            ),
                          );
                        },
                      ),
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

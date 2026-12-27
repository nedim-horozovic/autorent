import 'package:autorent_mobile/models/pickup_location.dart';
import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/models/vehicle.dart';
import 'package:autorent_mobile/providers/pickup_location_provider.dart';
import 'package:autorent_mobile/providers/reservation_provider.dart';
import 'package:autorent_mobile/screens/reservation_details_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ReservationFormScreen extends StatefulWidget {
  const ReservationFormScreen({super.key, required this.vehicle});

  final Vehicle vehicle;

  @override
  State<ReservationFormScreen> createState() => _ReservationFormScreenState();
}

class _ReservationFormScreenState extends State<ReservationFormScreen> {
  late DateTime _startAt;
  late DateTime _endAt;
  List<PickupLocation> _locations = [];
  int? _pickupLocationId;
  ReservationQuote? _quote;
  bool _loadingLocations = true;
  bool _quoting = false;
  bool _saving = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    final tomorrow = DateTime.now().add(const Duration(days: 1));
    _startAt = DateTime(tomorrow.year, tomorrow.month, tomorrow.day, 10);
    _endAt = _startAt.add(const Duration(days: 1));
    _pickupLocationId = widget.vehicle.pickupLocationId;
    _loadLocations();
  }

  Future<void> _loadLocations() async {
    try {
      final result = await context.read<PickupLocationProvider>().get(
            filter: {'page': 1, 'pageSize': 100},
          );
      if (!mounted) return;
      setState(() {
        _locations = result.items ?? [];
        _loadingLocations = false;
      });
      await _loadQuote();
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _loadingLocations = false;
        _error = e.toString();
      });
    }
  }

  Future<void> _loadQuote() async {
    if (widget.vehicle.id == null) return;
    setState(() {
      _quoting = true;
      _error = null;
    });
    try {
      final quote = await context.read<ReservationProvider>().getQuote(
            vehicleId: widget.vehicle.id!,
            startAt: _startAt,
            endAt: _endAt,
          );
      if (!mounted) return;
      setState(() {
        _quote = quote;
        _quoting = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _quote = null;
        _quoting = false;
        _error = e.toString();
      });
    }
  }

  Future<void> _pickDateTime({required bool start}) async {
    final current = start ? _startAt : _endAt;
    final date = await showDatePicker(
      context: context,
      initialDate: current,
      firstDate: DateTime.now(),
      lastDate: DateTime.now().add(const Duration(days: 365)),
    );
    if (date == null || !mounted) return;

    final time = await showTimePicker(
      context: context,
      initialTime: TimeOfDay.fromDateTime(current),
    );
    if (time == null || !mounted) return;

    final selected = DateTime(
      date.year,
      date.month,
      date.day,
      time.hour,
      time.minute,
    );
    setState(() {
      if (start) {
        _startAt = selected;
        if (!_endAt.isAfter(_startAt)) {
          _endAt = _startAt.add(const Duration(days: 1));
        }
      } else {
        _endAt = selected;
      }
    });
    await _loadQuote();
  }

  Future<void> _submit() async {
    if (widget.vehicle.id == null || _pickupLocationId == null || _quote == null) {
      return;
    }

    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Confirm reservation'),
        content: Text(
          'Send a reservation request for ${widget.vehicle.name ?? 'this vehicle'}?\n\n'
          'Total: ${_quote!.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${_quote!.currency ?? 'EUR'}',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, false),
            child: const Text('Back'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(dialogContext, true),
            child: const Text('Send request'),
          ),
        ],
      ),
    );
    if (confirmed != true || !mounted) return;

    setState(() => _saving = true);
    try {
      final reservation = await context.read<ReservationProvider>().create(
            vehicleId: widget.vehicle.id!,
            startAt: _startAt,
            endAt: _endAt,
            pickupLocationId: _pickupLocationId!,
          );
      if (!mounted) return;
      Navigator.of(context).pushReplacement(
        MaterialPageRoute(
          builder: (context) => ReservationDetailsScreen(
            reservationId: reservation.id!,
          ),
        ),
      );
    } catch (e) {
      if (!mounted) return;
      setState(() => _saving = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Reserve vehicle')),
      body: _loadingLocations
          ? const Center(child: CircularProgressIndicator())
          : ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Text(
                  widget.vehicle.name ?? '',
                  style: Theme.of(context)
                      .textTheme
                      .headlineSmall
                      ?.copyWith(fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 16),
                ListTile(
                  contentPadding: EdgeInsets.zero,
                  title: const Text('Pickup'),
                  subtitle: Text(_formatDateTime(_startAt)),
                  trailing: const Icon(Icons.schedule),
                  onTap: () => _pickDateTime(start: true),
                ),
                ListTile(
                  contentPadding: EdgeInsets.zero,
                  title: const Text('Return'),
                  subtitle: Text(_formatDateTime(_endAt)),
                  trailing: const Icon(Icons.schedule),
                  onTap: () => _pickDateTime(start: false),
                ),
                const SizedBox(height: 8),
                DropdownButtonFormField<int>(
                  initialValue: _pickupLocationId,
                  decoration: const InputDecoration(
                    labelText: 'Pickup location',
                    border: OutlineInputBorder(),
                  ),
                  items: _locations
                      .where((location) => location.id != null)
                      .map(
                        (location) => DropdownMenuItem<int>(
                          value: location.id,
                          child: Text(location.name ?? ''),
                        ),
                      )
                      .toList(),
                  onChanged: (value) {
                    setState(() => _pickupLocationId = value);
                  },
                ),
                const SizedBox(height: 20),
                if (_quoting)
                  const Center(child: CircularProgressIndicator())
                else if (_quote != null)
                  Card(
                    child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            '${_quote!.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${_quote!.currency ?? 'EUR'} / day',
                          ),
                          Text('Rental days: ${_quote!.rentalDays ?? 0}'),
                          const SizedBox(height: 8),
                          Text(
                            'Total: ${_quote!.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${_quote!.currency ?? 'EUR'}',
                            style: const TextStyle(fontWeight: FontWeight.bold),
                          ),
                        ],
                      ),
                    ),
                  ),
                if (_error != null) ...[
                  const SizedBox(height: 12),
                  Text(
                    _error!,
                    style: TextStyle(color: Theme.of(context).colorScheme.error),
                  ),
                ],
                const SizedBox(height: 20),
                FilledButton(
                  onPressed: _saving || _quote == null ? null : _submit,
                  child: Text(_saving ? 'Sending...' : 'Continue'),
                ),
              ],
            ),
    );
  }
}

String _formatDateTime(DateTime value) {
  final date =
      '${value.year.toString().padLeft(4, '0')}-${value.month.toString().padLeft(2, '0')}-${value.day.toString().padLeft(2, '0')}';
  final hour = value.hour.toString().padLeft(2, '0');
  final minute = value.minute.toString().padLeft(2, '0');
  return '$date $hour:$minute';
}

import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/vehicle.dart';
import 'package:autorent_desktop/providers/service_record_provider.dart';
import 'package:autorent_desktop/providers/vehicle_provider.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ServiceRecordFormScreen extends StatefulWidget {
  const ServiceRecordFormScreen({super.key});

  @override
  State<ServiceRecordFormScreen> createState() => _ServiceRecordFormScreenState();
}

class _ServiceRecordFormScreenState extends State<ServiceRecordFormScreen> {
  final TextEditingController _descriptionController = TextEditingController();
  List<Vehicle> _vehicles = [];
  int? _vehicleId;
  DateTime _serviceDate = DateTime.now();
  bool _loading = true;
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    _loadVehicles();
  }

  @override
  void dispose() {
    _descriptionController.dispose();
    super.dispose();
  }

  Future<void> _loadVehicles() async {
    try {
      final result = await context.read<VehicleProvider>().get(
            filter: {
              'page': 1,
              'pageSize': 100,
              'includeTotalCount': true,
            },
          );
      if (!mounted) return;
      setState(() {
        _vehicles = (result.items ?? [])
            .where((vehicle) => vehicle.status != 'Rented')
            .toList();
        _loading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => _loading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _pickDate() async {
    final picked = await showDatePicker(
      context: context,
      initialDate: _serviceDate,
      firstDate: DateTime(2020),
      lastDate: DateTime(2100),
    );
    if (picked == null) return;
    setState(() => _serviceDate = picked);
  }

  Future<void> _save() async {
    final description = _descriptionController.text.trim();
    if (_vehicleId == null) {
      alertBox(context, 'Error', 'Vehicle is required.');
      return;
    }
    if (description.isEmpty) {
      alertBox(context, 'Error', 'Description is required.');
      return;
    }

    setState(() => _saving = true);
    try {
      await context.read<ServiceRecordProvider>().insert({
        'vehicleId': _vehicleId,
        'serviceDate': DateTime(
          _serviceDate.year,
          _serviceDate.month,
          _serviceDate.day,
        ).toIso8601String(),
        'description': description,
      });
      if (!mounted) return;
      Navigator.of(context).pop('reload');
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => _saving = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  String _formatDate(DateTime value) {
    final month = value.month.toString().padLeft(2, '0');
    final day = value.day.toString().padLeft(2, '0');
    return '${value.year}-$month-$day';
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Add service note',
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: _loading
            ? const Center(child: CircularProgressIndicator())
            : Align(
                alignment: Alignment.topCenter,
                child: ConstrainedBox(
                  constraints: const BoxConstraints(maxWidth: 640),
                  child: Card(
                    child: Padding(
                      padding: const EdgeInsets.all(24),
                      child: Column(
                        mainAxisSize: MainAxisSize.min,
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Add service note',
                            style: Theme.of(context)
                                .textTheme
                                .headlineSmall
                                ?.copyWith(fontWeight: FontWeight.bold),
                          ),
                          const SizedBox(height: 20),
                          DropdownButtonFormField<int>(
                            initialValue: _vehicleId,
                            decoration: const InputDecoration(
                              labelText: 'Vehicle',
                              border: OutlineInputBorder(),
                            ),
                            items: _vehicles
                                .where((vehicle) => vehicle.id != null)
                                .map(
                                  (vehicle) => DropdownMenuItem<int>(
                                    value: vehicle.id,
                                    child: Text(
                                      '${vehicle.name ?? ''} (${vehicle.registrationNumber ?? ''})',
                                    ),
                                  ),
                                )
                                .toList(),
                            onChanged: _saving
                                ? null
                                : (value) => setState(() => _vehicleId = value),
                          ),
                          const SizedBox(height: 16),
                          InputDecorator(
                            decoration: const InputDecoration(
                              labelText: 'Service date',
                              border: OutlineInputBorder(),
                            ),
                            child: Row(
                              children: [
                                Expanded(child: Text(_formatDate(_serviceDate))),
                                TextButton(
                                  onPressed: _saving ? null : _pickDate,
                                  child: const Text('Choose date'),
                                ),
                              ],
                            ),
                          ),
                          const SizedBox(height: 16),
                          TextField(
                            controller: _descriptionController,
                            maxLines: 5,
                            maxLength: 1000,
                            enabled: !_saving,
                            decoration: const InputDecoration(
                              labelText: 'Work description',
                              border: OutlineInputBorder(),
                            ),
                          ),
                          const SizedBox(height: 16),
                          Row(
                            mainAxisAlignment: MainAxisAlignment.end,
                            children: [
                              OutlinedButton.icon(
                                onPressed: () => Navigator.of(context).pop(),
                                icon: const Icon(Icons.arrow_back),
                                label: const Text('Back'),
                              ),
                              const SizedBox(width: 12),
                              FilledButton.icon(
                                onPressed: _saving ? null : _save,
                                icon: const Icon(Icons.save_outlined),
                                label: Text(_saving ? 'Saving...' : 'Save'),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ),
                  ),
                ),
              ),
      ),
    );
  }
}

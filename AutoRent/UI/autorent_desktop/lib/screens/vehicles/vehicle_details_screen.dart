import 'dart:convert';

import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/reservation.dart';
import 'package:autorent_desktop/models/vehicle.dart';
import 'package:autorent_desktop/models/vehicle_image.dart';
import 'package:autorent_desktop/providers/reservation_provider.dart';
import 'package:autorent_desktop/providers/vehicle_provider.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_form_screen.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class VehicleDetailsScreen extends StatefulWidget {
  final int vehicleId;

  const VehicleDetailsScreen({super.key, required this.vehicleId});

  @override
  State<VehicleDetailsScreen> createState() => _VehicleDetailsScreenState();
}

class _VehicleDetailsScreenState extends State<VehicleDetailsScreen> {
  Vehicle? _vehicle;
  List<Reservation> _reservations = [];
  final Map<int, String> _imageContents = {};
  bool _loading = true;
  bool _changed = false;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    try {
      final provider = context.read<VehicleProvider>();
      final reservationProvider = context.read<ReservationProvider>();
      final vehicle = await provider.getById(widget.vehicleId);
      final reservations = await reservationProvider.get(filter: {
        'vehicleId': widget.vehicleId,
        'page': 1,
        'pageSize': 50,
        'includeTotalCount': true,
      });
      final contents = <int, String>{};
      for (final image in vehicle.images ?? <VehicleImage>[]) {
        if (image.id == null) continue;
        final content = await provider.getImage(widget.vehicleId, image.id!);
        if (content.base64Content != null) {
          contents[image.id!] = content.base64Content!;
        }
      }

      if (!mounted) return;
      setState(() {
        _vehicle = vehicle;
        _reservations = reservations.items ?? [];
        _imageContents
          ..clear()
          ..addAll(contents);
        _loading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => _loading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _openEdit() async {
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => VehicleFormScreen(vehicleId: widget.vehicleId),
      ),
    );
    if (refresh == 'reload') {
      _changed = true;
      await _load();
    }
  }

  Future<void> _uploadImage() async {
    final result = await FilePicker.pickFiles(type: FileType.image);
    if (result == null || result.files.isEmpty) {
      return;
    }

    final file = result.files.first;
    final bytes = await file.xFile.readAsBytes();
    if (!mounted) return;
    try {
      await context.read<VehicleProvider>().uploadImage(
            vehicleId: widget.vehicleId,
            fileName: file.name,
            bytes: bytes,
          );
      _changed = true;
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _deleteImage(VehicleImage image) async {
    if (image.id == null) return;
    try {
      await context.read<VehicleProvider>().deleteImage(
            widget.vehicleId,
            image.id!,
          );
      _changed = true;
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final vehicle = _vehicle;

    return MasterScreen(
      title: vehicle?.name ?? 'Vehicle details',
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: _loading
            ? const Center(child: CircularProgressIndicator())
            : vehicle == null
                ? const Center(child: Text('Vehicle was not found.'))
                : SingleChildScrollView(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Row(
                          children: [
                            OutlinedButton.icon(
                              onPressed: () => Navigator.of(context)
                                  .pop(_changed ? 'reload' : null),
                              icon: const Icon(Icons.arrow_back),
                              label: const Text('Back'),
                            ),
                            const SizedBox(width: 16),
                            Expanded(
                              child: Text(
                                vehicle.name ?? '',
                                style: theme.textTheme.headlineSmall
                                    ?.copyWith(fontWeight: FontWeight.bold),
                              ),
                            ),
                            FilledButton.icon(
                              onPressed: _openEdit,
                              icon: const Icon(Icons.edit_outlined),
                              label: const Text('Edit'),
                            ),
                          ],
                        ),
                        const SizedBox(height: 20),
                        Card(
                          elevation: 2,
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(12),
                          ),
                          child: Padding(
                            padding: const EdgeInsets.all(20),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                _detailRow('Registration', vehicle.registrationNumber),
                                _detailRow('Category', vehicle.categoryName),
                                _detailRow(
                                  'Daily price',
                                  '${vehicle.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${vehicle.currency ?? 'EUR'}',
                                ),
                                _detailRow('Fuel', vehicle.fuelTypeName),
                                _detailRow(
                                  'Transmission',
                                  vehicle.transmissionTypeName,
                                ),
                                _detailRow(
                                  'Seats',
                                  vehicle.seats?.toString() ?? '-',
                                ),
                                _detailRow(
                                  'Capacity',
                                  vehicle.capacityKg == null
                                      ? '-'
                                      : '${vehicle.capacityKg} kg',
                                ),
                                _detailRow(
                                  'Status',
                                  vehicle.status == 'InService'
                                      ? 'In service'
                                      : vehicle.status,
                                ),
                                _detailRow(
                                  'Pickup location',
                                  '${vehicle.pickupLocationName ?? ''} (${vehicle.cityName ?? ''})',
                                ),
                                _detailRow('Description', vehicle.description),
                              ],
                            ),
                          ),
                        ),
                        const SizedBox(height: 20),
                        Text(
                          'Reservation history',
                          style: theme.textTheme.titleMedium
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 12),
                        if (_reservations.isEmpty)
                          Text(
                            'No reservations for this vehicle',
                            style: theme.textTheme.bodyMedium
                                ?.copyWith(color: theme.colorScheme.outline),
                          )
                        else
                          Card(
                            elevation: 2,
                            clipBehavior: Clip.antiAlias,
                            shape: RoundedRectangleBorder(
                              borderRadius: BorderRadius.circular(12),
                            ),
                            child: SingleChildScrollView(
                              scrollDirection: Axis.horizontal,
                              child: DataTable(
                                columns: const [
                                  DataColumn(label: Text('User')),
                                  DataColumn(label: Text('Start')),
                                  DataColumn(label: Text('End')),
                                  DataColumn(label: Text('Total')),
                                  DataColumn(label: Text('Status')),
                                ],
                                rows: _reservations.map((reservation) {
                                  return DataRow(
                                    cells: [
                                      DataCell(Text(reservation.userFullName ?? '')),
                                      DataCell(Text(_formatDateTime(reservation.startAt))),
                                      DataCell(Text(_formatDateTime(reservation.endAt))),
                                      DataCell(Text(
                                        '${reservation.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
                                      )),
                                      DataCell(Text(reservation.status ?? '')),
                                    ],
                                  );
                                }).toList(),
                              ),
                            ),
                          ),
                        const SizedBox(height: 20),
                        Row(
                          children: [
                            Text(
                              'Images',
                              style: theme.textTheme.titleMedium
                                  ?.copyWith(fontWeight: FontWeight.bold),
                            ),
                            const Spacer(),
                            OutlinedButton.icon(
                              onPressed: _uploadImage,
                              icon: const Icon(Icons.upload_outlined),
                              label: const Text('Upload image'),
                            ),
                          ],
                        ),
                        const SizedBox(height: 12),
                        if ((vehicle.images ?? []).isEmpty)
                          Text(
                            'No images uploaded',
                            style: theme.textTheme.bodyMedium
                                ?.copyWith(color: theme.colorScheme.outline),
                          )
                        else
                          Wrap(
                            spacing: 12,
                            runSpacing: 12,
                            children: (vehicle.images ?? []).map((image) {
                              final content = image.id == null
                                  ? null
                                  : _imageContents[image.id!];
                              return SizedBox(
                                width: 180,
                                child: Card(
                                  clipBehavior: Clip.antiAlias,
                                  child: Column(
                                    crossAxisAlignment:
                                        CrossAxisAlignment.stretch,
                                    children: [
                                      SizedBox(
                                        height: 110,
                                        child: content == null
                                            ? const Center(
                                                child: Icon(
                                                  Icons.image_not_supported_outlined,
                                                ),
                                              )
                                            : Image.memory(
                                                base64Decode(content),
                                                fit: BoxFit.cover,
                                              ),
                                      ),
                                      Padding(
                                        padding: const EdgeInsets.all(8),
                                        child: Row(
                                          children: [
                                            Expanded(
                                              child: Text(
                                                image.isPrimary == true
                                                    ? 'Primary'
                                                    : (image.fileName ?? ''),
                                                overflow: TextOverflow.ellipsis,
                                              ),
                                            ),
                                            IconButton(
                                              tooltip: 'Delete image',
                                              icon: Icon(
                                                Icons.delete_outline,
                                                color: theme.colorScheme.error,
                                              ),
                                              onPressed: () =>
                                                  _deleteImage(image),
                                            ),
                                          ],
                                        ),
                                      ),
                                    ],
                                  ),
                                ),
                              );
                            }).toList(),
                          ),
                      ],
                    ),
                  ),
      ),
    );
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

  Widget _detailRow(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 10),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 160,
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

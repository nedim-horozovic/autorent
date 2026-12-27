import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/fuel_type.dart';
import 'package:autorent_desktop/models/pickup_location.dart';
import 'package:autorent_desktop/models/transmission_type.dart';
import 'package:autorent_desktop/models/vehicle.dart';
import 'package:autorent_desktop/models/vehicle_category.dart';
import 'package:autorent_desktop/providers/fuel_type_provider.dart';
import 'package:autorent_desktop/providers/pickup_location_provider.dart';
import 'package:autorent_desktop/providers/transmission_type_provider.dart';
import 'package:autorent_desktop/providers/vehicle_category_provider.dart';
import 'package:autorent_desktop/providers/vehicle_provider.dart';
import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:flutter_form_builder/flutter_form_builder.dart';
import 'package:provider/provider.dart';

class VehicleFormScreen extends StatefulWidget {
  final int? vehicleId;

  const VehicleFormScreen({super.key, this.vehicleId});

  @override
  State<VehicleFormScreen> createState() => _VehicleFormScreenState();
}

class _VehicleFormScreenState extends State<VehicleFormScreen> {
  final _formKey = GlobalKey<FormBuilderState>();
  Vehicle? _vehicle;
  List<VehicleCategory> _categories = [];
  List<FuelType> _fuelTypes = [];
  List<TransmissionType> _transmissionTypes = [];
  List<PickupLocation> _locations = [];
  bool _loading = true;
  bool _saving = false;
  String? _pickedFileName;
  List<int>? _pickedBytes;

  bool get _isEditing => widget.vehicleId != null;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    try {
      final categoryProvider = context.read<VehicleCategoryProvider>();
      final fuelProvider = context.read<FuelTypeProvider>();
      final transmissionProvider = context.read<TransmissionTypeProvider>();
      final locationProvider = context.read<PickupLocationProvider>();
      final vehicleProvider = context.read<VehicleProvider>();

      final categories = await categoryProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );
      final fuels = await fuelProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );
      final transmissions = await transmissionProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );
      final locations = await locationProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );

      Vehicle? vehicle;
      if (widget.vehicleId != null) {
        vehicle = await vehicleProvider.getById(widget.vehicleId!);
      }

      if (!mounted) return;
      setState(() {
        _categories = categories.items ?? [];
        _fuelTypes = fuels.items ?? [];
        _transmissionTypes = transmissions.items ?? [];
        _locations = locations.items ?? [];
        _vehicle = vehicle;
        _loading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _loading = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  Future<void> _pickImage() async {
    final result = await FilePicker.pickFiles(type: FileType.image);
    if (result == null || result.files.isEmpty) {
      return;
    }

    final file = result.files.first;
    final bytes = await file.xFile.readAsBytes();
    setState(() {
      _pickedFileName = file.name;
      _pickedBytes = bytes;
    });
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final title = _isEditing ? 'Edit Vehicle' : 'Add Vehicle';

    return MasterScreen(
      title: title,
      child: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(32),
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 820),
            child: Card(
              elevation: 2,
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(14),
              ),
              child: Padding(
                padding: const EdgeInsets.all(24),
                child: _loading
                    ? const SizedBox(
                        height: 180,
                        child: Center(child: CircularProgressIndicator()),
                      )
                    : FormBuilder(
                        key: _formKey,
                        initialValue: {
                          'name': _vehicle?.name ?? '',
                          'description': _vehicle?.description ?? '',
                          'categoryId': _vehicle?.categoryId,
                          'dailyPrice': _vehicle?.dailyPrice?.toString() ?? '',
                          'registrationNumber':
                              _vehicle?.registrationNumber ?? '',
                          'fuelTypeId': _vehicle?.fuelTypeId,
                          'transmissionTypeId': _vehicle?.transmissionTypeId,
                          'seats': _vehicle?.seats?.toString() ?? '',
                          'capacityKg': _vehicle?.capacityKg?.toString() ?? '',
                          'status': _vehicle?.status ?? 'Available',
                          'pickupLocationId': _vehicle?.pickupLocationId,
                        },
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            Text(
                              title,
                              style: theme.textTheme.headlineSmall
                                  ?.copyWith(fontWeight: FontWeight.bold),
                            ),
                            const SizedBox(height: 20),
                            _textField('name', 'Name', Icons.directions_car),
                            _textField(
                              'description',
                              'Description',
                              Icons.notes,
                              required: false,
                              maxLines: 3,
                            ),
                            _dropdown<int>(
                              'categoryId',
                              'Category',
                              _categories
                                  .where((item) => item.id != null)
                                  .map(
                                    (item) => DropdownMenuItem<int>(
                                      value: item.id,
                                      child: Text(item.name ?? ''),
                                    ),
                                  )
                                  .toList(),
                            ),
                            _textField(
                              'dailyPrice',
                              'Daily price (EUR)',
                              Icons.euro,
                            ),
                            _textField(
                              'registrationNumber',
                              'Registration',
                              Icons.pin_outlined,
                            ),
                            _dropdown<int>(
                              'fuelTypeId',
                              'Fuel type',
                              _fuelTypes
                                  .where((item) => item.id != null)
                                  .map(
                                    (item) => DropdownMenuItem<int>(
                                      value: item.id,
                                      child: Text(item.name ?? ''),
                                    ),
                                  )
                                  .toList(),
                            ),
                            _dropdown<int>(
                              'transmissionTypeId',
                              'Transmission',
                              _transmissionTypes
                                  .where((item) => item.id != null)
                                  .map(
                                    (item) => DropdownMenuItem<int>(
                                      value: item.id,
                                      child: Text(item.name ?? ''),
                                    ),
                                  )
                                  .toList(),
                            ),
                            _textField(
                              'seats',
                              'Seats',
                              Icons.event_seat_outlined,
                              required: false,
                            ),
                            _textField(
                              'capacityKg',
                              'Capacity (kg)',
                              Icons.scale_outlined,
                              required: false,
                            ),
                            _dropdown<String>(
                              'status',
                              'Status',
                              const [
                                DropdownMenuItem(
                                  value: 'Available',
                                  child: Text('Available'),
                                ),
                                DropdownMenuItem(
                                  value: 'Rented',
                                  child: Text('Rented'),
                                ),
                                DropdownMenuItem(
                                  value: 'InService',
                                  child: Text('In service'),
                                ),
                              ],
                            ),
                            _dropdown<int>(
                              'pickupLocationId',
                              'Pickup location',
                              _locations
                                  .where((item) => item.id != null)
                                  .map(
                                    (item) => DropdownMenuItem<int>(
                                      value: item.id,
                                      child: Text(
                                        '${item.name ?? ''} (${item.cityName ?? ''})',
                                      ),
                                    ),
                                  )
                                  .toList(),
                            ),
                            OutlinedButton.icon(
                              onPressed: _pickImage,
                              icon: const Icon(Icons.image_outlined),
                              label: Text(
                                _pickedFileName == null
                                    ? 'Choose image'
                                    : 'Image: $_pickedFileName',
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
                                  label: Text(
                                    _isEditing ? 'Save Changes' : 'Create',
                                  ),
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
      ),
    );
  }

  Widget _textField(
    String name,
    String label,
    IconData icon, {
    bool required = true,
    int maxLines = 1,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: FormBuilderTextField(
        name: name,
        maxLines: maxLines,
        decoration: InputDecoration(
          labelText: label,
          prefixIcon: Icon(icon, size: 20),
          border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
        ),
        validator: required
            ? (value) {
                if (value == null || value.trim().isEmpty) {
                  return '$label is required.';
                }
                return null;
              }
            : null,
      ),
    );
  }

  Widget _dropdown<T>(
    String name,
    String label,
    List<DropdownMenuItem<T>> items,
  ) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: FormBuilderDropdown<T>(
        name: name,
        decoration: InputDecoration(
          labelText: label,
          border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
        ),
        items: items,
        validator: (value) => value == null ? '$label is required.' : null,
      ),
    );
  }

  Future<void> _save() async {
    if (!(_formKey.currentState?.saveAndValidate() ?? false)) {
      return;
    }

    final formData = Map<String, dynamic>.from(_formKey.currentState!.value);
    final seatsText = (formData['seats'] as String?)?.trim() ?? '';
    final capacityText = (formData['capacityKg'] as String?)?.trim() ?? '';
    final price = double.tryParse((formData['dailyPrice'] as String).trim());
    final seats = seatsText.isEmpty ? null : int.tryParse(seatsText);
    final capacity = capacityText.isEmpty ? null : int.tryParse(capacityText);

    if (price == null || price <= 0) {
      _showError('Daily price must be greater than 0.');
      return;
    }
    if (seats == null && capacity == null) {
      _showError('Seats or capacity is required.');
      return;
    }
    if (seatsText.isNotEmpty && (seats == null || seats <= 0)) {
      _showError('Seats must be greater than 0.');
      return;
    }
    if (capacityText.isNotEmpty && (capacity == null || capacity <= 0)) {
      _showError('Capacity must be greater than 0.');
      return;
    }

    final request = {
      'name': (formData['name'] as String).trim(),
      'description': ((formData['description'] as String?) ?? '').trim(),
      'categoryId': formData['categoryId'],
      'dailyPrice': price,
      'registrationNumber': (formData['registrationNumber'] as String).trim(),
      'fuelTypeId': formData['fuelTypeId'],
      'transmissionTypeId': formData['transmissionTypeId'],
      'seats': seats,
      'capacityKg': capacity,
      'status': formData['status'],
      'pickupLocationId': formData['pickupLocationId'],
    };

    setState(() => _saving = true);
    try {
      final provider = context.read<VehicleProvider>();
      late Vehicle saved;
      if (_isEditing) {
        saved = await provider.update(widget.vehicleId!, request);
      } else {
        saved = await provider.insert(request);
      }

      if (_pickedBytes != null &&
          _pickedFileName != null &&
          saved.id != null) {
        await provider.uploadImage(
          vehicleId: saved.id!,
          fileName: _pickedFileName!,
          bytes: _pickedBytes!,
          isPrimary: true,
        );
      }

      if (!mounted) return;
      Navigator.of(context).pop('reload');
    } catch (e) {
      if (!mounted) return;
      setState(() => _saving = false);
      _showError(e.toString());
    }
  }

  void _showError(String message) {
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(message),
        backgroundColor: Theme.of(context).colorScheme.error,
      ),
    );
  }
}

import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/models/vehicle.dart';
import 'package:autorent_desktop/models/vehicle_category.dart';
import 'package:autorent_desktop/providers/vehicle_category_provider.dart';
import 'package:autorent_desktop/providers/vehicle_provider.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_details_screen.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_form_screen.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_image_thumb.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class VehicleListScreen extends StatefulWidget {
  const VehicleListScreen({super.key});

  @override
  State<VehicleListScreen> createState() => _VehicleListScreenState();
}

class _VehicleListScreenState extends State<VehicleListScreen> {
  late VehicleProvider _provider;
  SearchResult<Vehicle>? result;
  List<VehicleCategory> _categories = [];
  bool isLoading = true;
  int _page = 1;
  final int _pageSize = 10;
  int? _categoryId;
  String? _status;
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _provider = context.read<VehicleProvider>();
    _loadCategories();
    _load();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _loadCategories() async {
    try {
      final data = await context.read<VehicleCategoryProvider>().get(filter: {
        'page': 1,
        'pageSize': 100,
      });
      if (!mounted) return;
      setState(() => _categories = data.items ?? []);
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _load({int? page}) async {
    setState(() {
      isLoading = true;
      if (page != null) {
        _page = page;
      }
    });

    try {
      final filter = <String, dynamic>{
        'page': _page,
        'pageSize': _pageSize,
        'includeTotalCount': true,
      };
      final search = _searchController.text.trim();
      if (search.isNotEmpty) {
        filter['search'] = search;
      }
      if (_categoryId != null) {
        filter['categoryId'] = _categoryId;
      }
      if (_status != null && _status!.isNotEmpty) {
        filter['status'] = _status;
      }

      final data = await _provider.get(filter: filter);
      if (!mounted) return;
      setState(() {
        result = data;
        isLoading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => isLoading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _openDetails(Vehicle vehicle) async {
    if (vehicle.id == null) return;
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => VehicleDetailsScreen(vehicleId: vehicle.id!),
      ),
    );
    if (refresh == 'reload') {
      await _load();
    }
  }

  Future<void> _openForm(Vehicle? vehicle) async {
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => VehicleFormScreen(vehicleId: vehicle?.id),
      ),
    );
    if (refresh == 'reload') {
      await _load();
    }
  }

  int get _totalPages {
    final total = result?.totalCount ?? 0;
    if (total == 0) return 1;
    return ((total - 1) ~/ _pageSize) + 1;
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return MasterScreen(
      title: 'Fleet',
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _buildHeader(theme),
            const SizedBox(height: 20),
            _buildFilters(theme),
            const SizedBox(height: 16),
            if (isLoading)
              const Expanded(child: Center(child: CircularProgressIndicator()))
            else
              _buildTable(theme),
            if (!isLoading) _buildPager(theme),
          ],
        ),
      ),
    );
  }

  Widget _buildHeader(ThemeData theme) {
    return Row(
      children: [
        OutlinedButton.icon(
          onPressed: () => Navigator.of(context).pop(),
          icon: const Icon(Icons.arrow_back),
          label: const Text('Back'),
        ),
        const SizedBox(width: 16),
        Icon(Icons.directions_car, color: theme.colorScheme.primary, size: 28),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Fleet',
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold),
              ),
              Text(
                'Manage vehicles, prices and availability',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              ),
            ],
          ),
        ),
        FilledButton.icon(
          onPressed: () => _openForm(null),
          icon: const Icon(Icons.add),
          label: const Text('Add'),
        ),
      ],
    );
  }

  Widget _buildFilters(ThemeData theme) {
    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
        child: Row(
          children: [
            Expanded(
              flex: 3,
              child: TextField(
                controller: _searchController,
                decoration: InputDecoration(
                  labelText: 'Search by name or registration',
                  prefixIcon: const Icon(Icons.search),
                  border: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                  isDense: true,
                ),
                onSubmitted: (_) => _load(page: 1),
              ),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: DropdownButtonFormField<int?>(
                initialValue: _categoryId,
                decoration: InputDecoration(
                  labelText: 'Category',
                  border: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                  isDense: true,
                ),
                items: [
                  const DropdownMenuItem<int?>(
                    value: null,
                    child: Text('All categories'),
                  ),
                  ..._categories
                      .where((category) => category.id != null)
                      .map(
                        (category) => DropdownMenuItem<int?>(
                          value: category.id,
                          child: Text(category.name ?? ''),
                        ),
                      ),
                ],
                onChanged: (value) {
                  setState(() => _categoryId = value);
                  _load(page: 1);
                },
              ),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: DropdownButtonFormField<String?>(
                initialValue: _status,
                decoration: InputDecoration(
                  labelText: 'Status',
                  border: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                  isDense: true,
                ),
                items: const [
                  DropdownMenuItem<String?>(
                    value: null,
                    child: Text('All statuses'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Available',
                    child: Text('Available'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Rented',
                    child: Text('Rented'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'InService',
                    child: Text('In service'),
                  ),
                ],
                onChanged: (value) {
                  setState(() => _status = value);
                  _load(page: 1);
                },
              ),
            ),
            const SizedBox(width: 12),
            ElevatedButton.icon(
              onPressed: () => _load(page: 1),
              icon: const Icon(Icons.search),
              label: const Text('Search'),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildTable(ThemeData theme) {
    final items = result?.items ?? [];
    if (items.isEmpty) {
      return Expanded(
        child: Center(
          child: Text(
            'No vehicles found',
            style: theme.textTheme.titleMedium
                ?.copyWith(color: theme.colorScheme.outline),
          ),
        ),
      );
    }

    return Expanded(
      child: Card(
        elevation: 2,
        clipBehavior: Clip.antiAlias,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        child: SingleChildScrollView(
          child: DataTable(
            headingRowColor: WidgetStateProperty.all(
              theme.colorScheme.primaryContainer.withValues(alpha: 0.5),
            ),
            columns: const [
              DataColumn(label: Text('Image')),
              DataColumn(label: Text('Name')),
              DataColumn(label: Text('Category')),
              DataColumn(label: Text('Registration')),
              DataColumn(label: Text('Status')),
              DataColumn(label: Text('Price')),
              DataColumn(label: Text('Actions')),
            ],
            rows: items.map((item) {
              return DataRow(
                onSelectChanged: (_) => _openDetails(item),
                cells: [
                  DataCell(
                    VehicleImageThumb(
                      vehicleId: item.id,
                      imageId: item.primaryImageId,
                    ),
                  ),
                  DataCell(Text(item.name ?? '')),
                  DataCell(Text(item.categoryName ?? '')),
                  DataCell(Text(item.registrationNumber ?? '')),
                  DataCell(_statusChip(item.status, theme)),
                  DataCell(Text(_priceLabel(item))),
                  DataCell(
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        IconButton(
                          tooltip: 'Details',
                          icon: Icon(
                            Icons.visibility_outlined,
                            color: theme.colorScheme.primary,
                          ),
                          onPressed: () => _openDetails(item),
                        ),
                        IconButton(
                          tooltip: 'Edit',
                          icon: Icon(
                            Icons.edit_outlined,
                            color: theme.colorScheme.primary,
                          ),
                          onPressed: () => _openForm(item),
                        ),
                        IconButton(
                          tooltip: 'Delete',
                          icon: Icon(
                            Icons.delete_outline,
                            color: theme.colorScheme.error,
                          ),
                          onPressed: () => _confirmDelete(item, theme),
                        ),
                      ],
                    ),
                  ),
                ],
              );
            }).toList(),
          ),
        ),
      ),
    );
  }

  Widget _buildPager(ThemeData theme) {
    return Padding(
      padding: const EdgeInsets.only(top: 12),
      child: Row(
        children: [
          Text(
            'Page $_page of $_totalPages',
            style: theme.textTheme.bodyMedium,
          ),
          const Spacer(),
          OutlinedButton(
            onPressed: _page > 1 ? () => _load(page: _page - 1) : null,
            child: const Text('Previous'),
          ),
          const SizedBox(width: 8),
          OutlinedButton(
            onPressed: _page < _totalPages ? () => _load(page: _page + 1) : null,
            child: const Text('Next'),
          ),
        ],
      ),
    );
  }

  Widget _statusChip(String? status, ThemeData theme) {
    final label = status == 'InService' ? 'In service' : (status ?? '');
    Color color = theme.colorScheme.primary;
    if (status == 'Available') {
      color = Colors.green.shade700;
    } else if (status == 'Rented') {
      color = Colors.orange.shade800;
    } else if (status == 'InService') {
      color = theme.colorScheme.error;
    }

    return Text(
      label,
      style: TextStyle(fontWeight: FontWeight.w600, color: color),
    );
  }

  String _priceLabel(Vehicle vehicle) {
    final price = vehicle.dailyPrice?.toStringAsFixed(2) ?? '0.00';
    final currency = vehicle.currency ?? 'EUR';
    return '$price $currency';
  }

  void _confirmDelete(Vehicle item, ThemeData theme) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Delete vehicle'),
        content: Text(
          'Are you sure you want to delete ${item.name ?? 'this vehicle'}?',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext),
            child: const Text('Cancel'),
          ),
          FilledButton(
            style: FilledButton.styleFrom(
              backgroundColor: theme.colorScheme.error,
            ),
            onPressed: () async {
              if (item.id == null) return;
              try {
                await _provider.remove(item.id!);
                if (!dialogContext.mounted) return;
                Navigator.pop(dialogContext);
                await _load();
              } on Exception catch (e) {
                if (!dialogContext.mounted) return;
                Navigator.pop(dialogContext);
                if (!mounted) return;
                alertBox(context, 'Error', e.toString());
              }
            },
            child: const Text('Delete'),
          ),
        ],
      ),
    );
  }
}

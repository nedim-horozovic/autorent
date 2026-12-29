import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/models/service_record.dart';
import 'package:autorent_desktop/providers/service_record_provider.dart';
import 'package:autorent_desktop/screens/service_records/service_record_form_screen.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_details_screen.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ServiceRecordListScreen extends StatefulWidget {
  const ServiceRecordListScreen({super.key});

  @override
  State<ServiceRecordListScreen> createState() => _ServiceRecordListScreenState();
}

class _ServiceRecordListScreenState extends State<ServiceRecordListScreen> {
  late ServiceRecordProvider _provider;
  SearchResult<ServiceRecord>? result;
  bool isLoading = true;
  int _page = 1;
  final int _pageSize = 10;
  String? _status;
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _provider = context.read<ServiceRecordProvider>();
    _load();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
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

  Future<void> _openForm() async {
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(builder: (context) => const ServiceRecordFormScreen()),
    );
    if (refresh == 'reload') {
      await _load(page: 1);
    }
  }

  Future<void> _openVehicle(ServiceRecord record) async {
    if (record.vehicleId == null) return;
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => VehicleDetailsScreen(vehicleId: record.vehicleId!),
      ),
    );
    if (!mounted) return;
    await _load();
  }

  Future<void> _complete(ServiceRecord record) async {
    if (record.id == null) return;
    try {
      await _provider.complete(record.id!);
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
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
      title: 'Service log',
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
        Icon(Icons.build_outlined, color: theme.colorScheme.primary, size: 28),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Service log',
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold),
              ),
              Text(
                'Search by vehicle or work description',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              ),
            ],
          ),
        ),
        FilledButton.icon(
          onPressed: _openForm,
          icon: const Icon(Icons.add),
          label: const Text('Add service note'),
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
              child: TextField(
                controller: _searchController,
                decoration: InputDecoration(
                  labelText: 'Search',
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
            SizedBox(
              width: 180,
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
                    value: 'In Service',
                    child: Text('In Service'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Completed',
                    child: Text('Completed'),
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
            'No service records found',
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
              DataColumn(label: Text('Vehicle')),
              DataColumn(label: Text('Date')),
              DataColumn(label: Text('Description')),
              DataColumn(label: Text('Status')),
              DataColumn(label: Text('Actions')),
            ],
            rows: items.map((item) {
              return DataRow(
                cells: [
                  DataCell(Text(item.vehicleName ?? '')),
                  DataCell(Text(_formatDate(item.serviceDate))),
                  DataCell(
                    SizedBox(
                      width: 280,
                      child: Text(
                        item.description ?? '',
                        overflow: TextOverflow.ellipsis,
                      ),
                    ),
                  ),
                  DataCell(_statusChip(item.status)),
                  DataCell(
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        TextButton(
                          onPressed: () => _openVehicle(item),
                          child: const Text('Vehicle'),
                        ),
                        if (item.status == 'In Service')
                          TextButton(
                            onPressed: () => _complete(item),
                            child: const Text('Complete'),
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

  Widget _statusChip(String? status) {
    final color = status == 'Completed'
        ? Colors.green.shade700
        : Colors.amber.shade800;
    return Text(
      status ?? '',
      style: TextStyle(color: color, fontWeight: FontWeight.w600),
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

  String _formatDate(String? value) {
    if (value == null || value.isEmpty) return '-';
    final parsed = DateTime.tryParse(value);
    if (parsed == null) return value;
    final month = parsed.month.toString().padLeft(2, '0');
    final day = parsed.day.toString().padLeft(2, '0');
    return '${parsed.year}-$month-$day';
  }
}

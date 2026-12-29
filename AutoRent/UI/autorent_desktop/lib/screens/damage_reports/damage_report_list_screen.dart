import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/damage_report.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/providers/damage_report_provider.dart';
import 'package:autorent_desktop/screens/damage_reports/damage_report_details_screen.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class DamageReportListScreen extends StatefulWidget {
  const DamageReportListScreen({super.key});

  @override
  State<DamageReportListScreen> createState() => _DamageReportListScreenState();
}

class _DamageReportListScreenState extends State<DamageReportListScreen> {
  late DamageReportProvider _provider;
  SearchResult<DamageReport>? result;
  bool isLoading = true;
  int _page = 1;
  final int _pageSize = 10;
  String? _status;
  String? _type;
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _provider = context.read<DamageReportProvider>();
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
      if (_type != null && _type!.isNotEmpty) {
        filter['type'] = _type;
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

  Future<void> _runAction(Future<void> Function() action) async {
    try {
      await action();
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _openDetails(DamageReport report) async {
    if (report.id == null) return;
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => DamageReportDetailsScreen(reportId: report.id!),
      ),
    );
    if (!mounted) return;
    await _load();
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
      title: 'Damage reports',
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
        Icon(Icons.report_problem_outlined,
            color: theme.colorScheme.primary, size: 28),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Damage reports',
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold),
              ),
              Text(
                'Search by customer, vehicle or keyword',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              ),
            ],
          ),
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
                    value: 'Received',
                    child: Text('Received'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'In progress',
                    child: Text('In progress'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Resolved',
                    child: Text('Resolved'),
                  ),
                ],
                onChanged: (value) {
                  setState(() => _status = value);
                  _load(page: 1);
                },
              ),
            ),
            const SizedBox(width: 12),
            SizedBox(
              width: 200,
              child: DropdownButtonFormField<String?>(
                initialValue: _type,
                decoration: InputDecoration(
                  labelText: 'Type',
                  border: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                  isDense: true,
                ),
                items: const [
                  DropdownMenuItem<String?>(
                    value: null,
                    child: Text('All types'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Malfunction',
                    child: Text('Malfunction'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Physical damage',
                    child: Text('Physical damage'),
                  ),
                  DropdownMenuItem<String?>(
                    value: 'Functional issue',
                    child: Text('Functional issue'),
                  ),
                ],
                onChanged: (value) {
                  setState(() => _type = value);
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
            'No damage reports found',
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
          child: SingleChildScrollView(
            scrollDirection: Axis.horizontal,
            child: DataTable(
              headingRowColor: WidgetStateProperty.all(
                theme.colorScheme.primaryContainer.withValues(alpha: 0.5),
              ),
              columns: const [
                DataColumn(label: Text('Customer')),
                DataColumn(label: Text('Vehicle')),
                DataColumn(label: Text('Type')),
                DataColumn(label: Text('Description')),
                DataColumn(label: Text('Status')),
                DataColumn(label: Text('Assigned')),
                DataColumn(label: Text('Actions')),
              ],
              rows: items.map((item) {
                return DataRow(
                  onSelectChanged: (_) => _openDetails(item),
                  cells: [
                    DataCell(Text(item.userFullName ?? '')),
                    DataCell(Text(item.vehicleName ?? '')),
                    DataCell(Text(item.type ?? '')),
                    DataCell(
                      SizedBox(
                        width: 220,
                        child: Text(
                          item.description ?? '',
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                    ),
                    DataCell(_statusChip(item.status)),
                    DataCell(Text(item.assignedToUserName ?? '—')),
                    DataCell(
                      Row(
                        mainAxisSize: MainAxisSize.min,
                        children: _actionsFor(item),
                      ),
                    ),
                  ],
                );
              }).toList(),
            ),
          ),
        ),
      ),
    );
  }

  Widget _statusChip(String? status) {
    Color color;
    switch (status) {
      case 'Received':
        color = Colors.amber.shade800;
        break;
      case 'In progress':
        color = Colors.blue.shade700;
        break;
      case 'Resolved':
        color = Colors.green.shade700;
        break;
      default:
        color = Colors.grey.shade700;
    }
    return Text(
      status ?? '',
      style: TextStyle(color: color, fontWeight: FontWeight.w600),
    );
  }

  List<Widget> _actionsFor(DamageReport item) {
    final actions = <Widget>[
      TextButton(
        onPressed: () => _openDetails(item),
        child: const Text('Details'),
      ),
    ];
    if (item.id == null) return actions;
    if (item.status == 'Received') {
      actions.add(
        TextButton(
          onPressed: () => _runAction(() async {
            await _provider.start(item.id!);
          }),
          child: const Text('Start'),
        ),
      );
    } else if (item.status == 'In progress') {
      actions.add(
        TextButton(
          onPressed: () => _runAction(() async {
            await _provider.resolve(item.id!);
          }),
          child: const Text('Resolve'),
        ),
      );
    }
    return actions;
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
}

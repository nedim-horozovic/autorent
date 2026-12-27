import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/providers/base_provider.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';

class CodebookColumn<T> {
  final String label;
  final String Function(T item) value;

  const CodebookColumn({required this.label, required this.value});
}

class CodebookListScreen<T> extends StatefulWidget {
  final String title;
  final String subtitle;
  final IconData icon;
  final BaseProvider<T> Function(BuildContext context) providerOf;
  final int? Function(T item) idOf;
  final String Function(T item) nameOf;
  final bool? Function(T item) isActiveOf;
  final List<CodebookColumn<T>> columns;
  final Widget Function(T? item) formBuilder;

  const CodebookListScreen({
    super.key,
    required this.title,
    required this.subtitle,
    required this.icon,
    required this.providerOf,
    required this.idOf,
    required this.nameOf,
    required this.isActiveOf,
    required this.columns,
    required this.formBuilder,
  });

  @override
  State<CodebookListScreen<T>> createState() => _CodebookListScreenState<T>();
}

class _CodebookListScreenState<T> extends State<CodebookListScreen<T>> {
  late BaseProvider<T> _provider;
  SearchResult<T>? result;
  bool isLoading = true;
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _provider = widget.providerOf(context);
    _load();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _load({String? name}) async {
    setState(() => isLoading = true);
    try {
      final data = await _provider.get(filter: {
        'name': name ?? _searchController.text,
        'page': 1,
        'pageSize': 100,
        'includeTotalCount': true,
      });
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

  Future<void> _openForm(T? item) async {
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(builder: (context) => widget.formBuilder(item)),
    );
    if (refresh == 'reload') {
      await _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return MasterScreen(
      title: widget.title,
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _buildHeader(theme),
            const SizedBox(height: 20),
            _buildSearch(theme),
            const SizedBox(height: 16),
            if (isLoading)
              const Expanded(child: Center(child: CircularProgressIndicator()))
            else
              _buildTable(theme),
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
        Icon(widget.icon, color: theme.colorScheme.primary, size: 28),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                widget.title,
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold),
              ),
              Text(
                widget.subtitle,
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

  Widget _buildSearch(ThemeData theme) {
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
                  labelText: 'Search by name',
                  prefixIcon: const Icon(Icons.search),
                  border: OutlineInputBorder(
                    borderRadius: BorderRadius.circular(8),
                  ),
                  isDense: true,
                ),
                onSubmitted: (_) => _load(),
              ),
            ),
            const SizedBox(width: 12),
            ElevatedButton.icon(
              onPressed: _load,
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
            'No records found',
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
            columns: [
              ...widget.columns.map((column) => DataColumn(label: Text(column.label))),
              const DataColumn(label: Text('Status')),
              const DataColumn(label: Text('Actions')),
            ],
            rows: items.map((item) {
              return DataRow(
                onSelectChanged: (_) => _openForm(item),
                cells: [
                  ...widget.columns.map(
                    (column) => DataCell(Text(column.value(item))),
                  ),
                  DataCell(_statusChip(widget.isActiveOf(item), theme)),
                  DataCell(
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: [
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

  Widget _statusChip(bool? isActive, ThemeData theme) {
    final active = isActive ?? false;
    return Text(
      active ? 'Active' : 'Inactive',
      style: TextStyle(
        fontWeight: FontWeight.w600,
        color: active ? Colors.green.shade700 : theme.colorScheme.error,
      ),
    );
  }

  void _confirmDelete(T item, ThemeData theme) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Delete record'),
        content: Text(
          'Are you sure you want to delete ${widget.nameOf(item)}?',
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
              final id = widget.idOf(item);
              if (id == null) return;
              try {
                await _provider.remove(id);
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

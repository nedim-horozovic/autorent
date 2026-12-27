import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:flutter/material.dart';
import 'package:flutter_form_builder/flutter_form_builder.dart';

class CodebookDropdownOption {
  final int id;
  final String label;

  const CodebookDropdownOption({required this.id, required this.label});
}

class CodebookFormFieldConfig {
  final String name;
  final String label;
  final IconData icon;
  final bool required;
  final int maxLines;

  const CodebookFormFieldConfig({
    required this.name,
    required this.label,
    required this.icon,
    this.required = true,
    this.maxLines = 1,
  });
}

class CodebookFormScreen extends StatefulWidget {
  final String listTitle;
  final String createTitle;
  final String editTitle;
  final bool isEditing;
  final Map<String, dynamic> initialValue;
  final List<CodebookFormFieldConfig> fields;
  final String? dropdownName;
  final String? dropdownLabel;
  final Future<List<CodebookDropdownOption>> Function()? loadDropdown;
  final Future<void> Function(Map<String, dynamic> data) onSave;

  const CodebookFormScreen({
    super.key,
    required this.listTitle,
    required this.createTitle,
    required this.editTitle,
    required this.isEditing,
    required this.initialValue,
    required this.fields,
    required this.onSave,
    this.dropdownName,
    this.dropdownLabel,
    this.loadDropdown,
  });

  @override
  State<CodebookFormScreen> createState() => _CodebookFormScreenState();
}

class _CodebookFormScreenState extends State<CodebookFormScreen> {
  final _formKey = GlobalKey<FormBuilderState>();
  List<CodebookDropdownOption> _options = [];
  bool _loadingOptions = false;
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    if (widget.loadDropdown != null) {
      _loadOptions();
    }
  }

  Future<void> _loadOptions() async {
    setState(() => _loadingOptions = true);
    try {
      final options = await widget.loadDropdown!();
      if (!mounted) return;
      setState(() {
        _options = options;
        _loadingOptions = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _loadingOptions = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return MasterScreen(
      title: widget.isEditing ? widget.editTitle : widget.createTitle,
      child: Center(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(32),
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 720),
            child: Card(
              elevation: 2,
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(14),
              ),
              child: Padding(
                padding: const EdgeInsets.all(24),
                child: _loadingOptions
                    ? const SizedBox(
                        height: 180,
                        child: Center(child: CircularProgressIndicator()),
                      )
                    : FormBuilder(
                        key: _formKey,
                        initialValue: widget.initialValue,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.stretch,
                          children: [
                            Text(
                              widget.isEditing
                                  ? widget.editTitle
                                  : widget.createTitle,
                              style: theme.textTheme.headlineSmall
                                  ?.copyWith(fontWeight: FontWeight.bold),
                            ),
                            const SizedBox(height: 20),
                            ...widget.fields.map(_buildTextField),
                            if (widget.dropdownName != null) ...[
                              const SizedBox(height: 16),
                              FormBuilderDropdown<int>(
                                name: widget.dropdownName!,
                                decoration: InputDecoration(
                                  labelText: widget.dropdownLabel,
                                  border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(8),
                                  ),
                                ),
                                items: _options
                                    .map(
                                      (option) => DropdownMenuItem<int>(
                                        value: option.id,
                                        child: Text(option.label),
                                      ),
                                    )
                                    .toList(),
                                validator: (value) => value == null
                                    ? '${widget.dropdownLabel} is required.'
                                    : null,
                              ),
                            ],
                            const SizedBox(height: 8),
                            FormBuilderCheckbox(
                              name: 'isActive',
                              title: const Text('Active'),
                              decoration:
                                  const InputDecoration(border: InputBorder.none),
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
                                    widget.isEditing ? 'Save Changes' : 'Create',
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

  Widget _buildTextField(CodebookFormFieldConfig field) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: FormBuilderTextField(
        name: field.name,
        maxLines: field.maxLines,
        decoration: InputDecoration(
          labelText: field.label,
          prefixIcon: Icon(field.icon, size: 20),
          border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
        ),
        validator: field.required
            ? (value) {
                if (value == null || value.trim().isEmpty) {
                  return '${field.label} is required.';
                }
                return null;
              }
            : null,
      ),
    );
  }

  Future<void> _save() async {
    if (!(_formKey.currentState?.saveAndValidate() ?? false)) {
      return;
    }

    final formData = Map<String, dynamic>.from(_formKey.currentState!.value);
    for (final field in widget.fields) {
      final value = formData[field.name];
      if (value is String) {
        formData[field.name] = value.trim();
      }
    }
    formData['isActive'] = formData['isActive'] ?? true;

    setState(() => _saving = true);
    try {
      await widget.onSave(formData);
      if (!mounted) return;
      Navigator.of(context).pop('reload');
    } catch (e) {
      if (!mounted) return;
      setState(() => _saving = false);
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(e.toString()),
          backgroundColor: Theme.of(context).colorScheme.error,
        ),
      );
    }
  }
}

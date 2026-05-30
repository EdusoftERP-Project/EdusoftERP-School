/**
 * FeatureNavComponent - Renders and manages the top sub-navigation bar dynamically.
 */
class FeatureNavComponent {
    constructor(options = {}) {
        this.containerEl = document.getElementById(options.containerId);
        this.onChange = options.onChange || null;
        this.activeValue = options.activeFeature || 'subject_master';

        const defaultFeatures = [
            { value: 'subject_type', label: 'Subject Type Master' },
            { value: 'subject_master', label: 'Subject Master' },
            { value: 'subject_teacher_count', label: 'Subject Teacher Count' },
            { value: 'subject_assign_teacher', label: 'Subject Assign Teacher' },
            { value: 'division_subject_assignment', label: 'Division Subject Assignment' },
            { value: 'division_teacher_assignment', label: 'Division Teacher Assignment' },
            { value: 'period_configuration', label: 'Period Configuration' },
            { value: 'subject_period_duration', label: 'Subject Duration Setup' }
        ];

        this.features = options.features || defaultFeatures;

        if (this.containerEl) {
            this.render();
        }
    }

    render() {
        if (!this.containerEl) return;
        this.containerEl.className = 'tt-feature-nav';

        let optionsHtml = '';
        this.features.forEach(feat => {
            const isChecked = feat.value === this.activeValue ? 'checked' : '';
            optionsHtml += `
                <label class="tt-feature-radio">
                    <input type="radio" name="tt_module_dyn" value="${feat.value}" ${isChecked} /> ${feat.label}
                </label>
            `;
        });

        this.containerEl.innerHTML = `
            <div class="tt-feature-nav-title">
                <i class="fas fa-th-large"></i> Time Table Modules
            </div>
            <div class="tt-feature-options">
                ${optionsHtml}
            </div>
        `;

        // Bind events
        this.containerEl.querySelectorAll('input[type="radio"]').forEach(radio => {
            radio.addEventListener('change', (e) => {
                this.activeValue = e.target.value;
                if (this.onChange) {
                    this.onChange(this.activeValue);
                }
            });
        });
    }
}

window.FeatureNavComponent = FeatureNavComponent;

document.addEventListener("DOMContentLoaded", () => {
    const svc = new ResourceMasterService("ClassTTResource.aspx");
    
    // Create visual consistency using standard Sub-Navigation component
    const featureNav = new FeatureNavComponent({
        containerId: 'featureNavContainer',
        activeFeature: 'resource_master',
        features: [
            { value: 'resource_master', label: 'Resource Master' },
            { value: 'subject_resource_mapping', label: 'Subject Resource Mapping' },
            { value: 'teacher_availability', label: 'Teacher Availability Rule' },
            { value: 'teacher_constraint_rule', label: 'Teacher Constraint Rule' }
        ],
        onChange: (f) => {
            list.activeModule = f;
            list.render();
            list.load();
        }
    });
    featureNav.render();

    const resourceModal = new ResourceMasterModal({
        service: svc,
        onSaveComplete: () => list.load()
    });

    const mappingModal = new SubjectResourceMappingModal({
        service: svc,
        onSaveComplete: () => list.load()
    });

    const constraintModal = new TeacherConstraintModal({
        service: svc,
        onSaveComplete: () => list.load()
    });

    const list = new ResourceListCard({
        containerId: 'resourceListContainer',
        service: svc,
        onOpenModal: () => {
            if (list.activeModule === 'resource_master') resourceModal.open();
            else if (list.activeModule === 'subject_resource_mapping') mappingModal.open();
            else constraintModal.open();
        },
        onEdit: (item) => {
            if (list.activeModule === 'resource_master') resourceModal.edit(item);
            else if (list.activeModule === 'subject_resource_mapping') mappingModal.edit(item);
            else constraintModal.edit(item);
        }
    });

    // Pre-load active default state
    list.activeModule = 'resource_master';

    // Boot up sequence
    list.render();
    list.load();
});

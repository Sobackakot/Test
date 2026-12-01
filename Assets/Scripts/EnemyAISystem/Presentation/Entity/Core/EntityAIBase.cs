using UnityEngine;
using UnityEngine.AI;

namespace Lucky38.EnemyAI.Presentation.Entity
{
    [RequireComponent(typeof(EntityConponent))]
    public abstract class EntityAIBase : MonoBehaviour, IEntity
    {
        ITargetSingleRepository _repTarSingl;
        public ITargetSingleRepository repTarSingl => _repTarSingl;
        BehaviorTreeAI tree;
        ITargetTransientRepository _repTarTrans;
        public ITargetTransientRepository repTarTrans => _repTarTrans;

        [SerializeField] private EntityConfige _config;
        public IEntityConfig config => _config;

        private IRepositorySubject _repositorySubject;
        public IRepositorySubject repositorySubject => _repositorySubject;


        private IEntityContext _context;
        public IEntityContext context => _context;
         

        private IEntityComponent _components;
        public IEntityComponent components => _components;


        private IBehaviourHandler _behaviourHandler;
        public IBehaviourHandler behaviourHandler => _behaviourHandler;


        private IStateMachine _stateMachine;
        public IStateMachine stateMachine => _stateMachine;


        private IPlaner<IEntityContext> _planer;
        public IPlaner<IEntityContext> planer => _planer;

        private IEntityViewModel _viewModel;
        public IEntityViewModel ViewModel => _viewModel;
        public void BindViewModel(IEntityViewModel viewModel) => _viewModel = viewModel;



        public void InitializeEntityAI(

            IRepositorySubject entityRepository,
            IEntityContext context, 
            IBehaviourHandler behaviourHandler,
            IStateMachine stateMachine,
            IPlaner<IEntityContext> planer)
        {
            _repositorySubject = entityRepository;
            _context = context; 
            _behaviourHandler = behaviourHandler;
            _stateMachine = stateMachine;
            _planer = planer;
            _repTarTrans = new TargetTransientRepository();
        }
        private void Awake()
        {
            if (_viewModel == null)
                _viewModel = new EntityViewModel();
            _repTarSingl = FindObjectOfType<TargetSingleRepository>();
            _components = GetComponent<EntityConponent>(); 
        }
        private void OnDestroy()
        {
            _viewModel?.Dispose();
        }
        private void Start()
        { 
            stateMachine?.SetState(StateType.Idle);
        }
        private void OnEnable()
        {
            if (components.agent != null)
            {
                components.agent.enabled = false;
                components.agent.enabled = true;
                Initializable();
            }   
        }
        private void OnDisable()
        {
            Disposable();
        }
        public void Initializable()
        {
            repositorySubject?.InvokeAction(EntityActionType.EntityReg, config.entityId, this);
            planer?.SubscribeActions(context);
            
            tree = new BehaviorTreeAI(this); 
        }

        public void Disposable()
        {
            repositorySubject?.InvokeAction(EntityActionType.EntityUnreg, config.entityId, this);
            planer?.UnsubscribeActions(context);
        } 
        public void Tick()
        {
            stateMachine?.UpdateState();
            if (gameObject.activeInHierarchy)
                tree?.Tick();
        }
        public void LateTick()
        {
            stateMachine?.LateUpdateState();
        }
        public void FixedTick()
        {
            stateMachine?.FixedUpdateState();
            planer?.UpdateContext(context);
        }
         
    }
}



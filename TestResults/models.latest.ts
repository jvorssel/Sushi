
export enum Gender {
    Undefined = 0,
    Male = 1,
    Female = 2
}

/**
 * Another Generic class with a constraint.
 * Sushi.TestModels.ConstrainedGeneric`1
 * @template {any} T
 */
export class ConstrainedGeneric<T> {

    /**
     * The generic value.
     * @type (T)
     */
    data!: T;

    /**
     * Another field.
     * @type (string | null)
     */
    name: string | null = null;

    constructor(value: Partial<ConstrainedGeneric<T>> = {}) {
        if (value.data !== undefined) this.data = value.data;
        if (value.name !== undefined) this.name = value.name;
    }
}

/**
 * A class with const values.
 * Sushi.TestModels.ConstValues
 */
export class ConstValues {

    /**
     * A Static value.
     * @type (string)
     */
    static static: string = "Static";

    /**
     * The First value.
     * @type (string)
     */
    static readonly first: string = "First";

    /**
     * The Last value.
     * @type (string)
     */
    static readonly last: string = "Last";

}

/**
 * Another Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericComplexStandalone`2
 * @template {any} TFirst
 * @template {any} TSecond
 */
export class GenericComplexStandalone<TFirst, TSecond> {

    /**
     * The first list of values.
     * @type (Array<TFirst>)
     */
    first: Array<TFirst> = [];

    /**
     * The second list of values.
     * @type (Array<TSecond>)
     */
    second: Array<TSecond> = [];

    /**
     * The total amount of available entries.
     * @type (number)
     */
    totalAmount!: number;

    constructor(value: Partial<GenericComplexStandalone<TFirst, TSecond>> = {}) {
        if (value.first !== undefined) this.first = value.first;
        if (value.second !== undefined) this.second = value.second;
        if (value.totalAmount !== undefined) this.totalAmount = value.totalAmount;
    }
}

/**
 * A Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericStandalone`1
 * @template {any} TEntry
 */
export class GenericStandalone<TEntry> {

    /**
     * The list of values.
     * @type (Array<TEntry>)
     */
    values: Array<TEntry> = [];

    /**
     * The total amount of available entries.
     * @type (number)
     */
    totalAmount!: number;

    constructor(value: Partial<GenericStandalone<TEntry>> = {}) {
        if (value.values !== undefined) this.values = value.values;
        if (value.totalAmount !== undefined) this.totalAmount = value.totalAmount;
    }
}

/**
 * .
 * Sushi.TestModels.ScriptModel
 */
export class ScriptModel {

}

/**
 * The view model base class.
 * Sushi.TestModels.ViewModel
 * @extends ScriptModel
 */
export class ViewModel extends ScriptModel {

    /**
     * The view model identifier.
     * @type (string)
     */
    guid: string = "";

    /**
     * When this view model was created.
     * @type (string)
     */
    createdOn: string = (new Date()).toISOString();

    constructor(value: Partial<ViewModel> = {}) {
        super();

        if (value.guid !== undefined) this.guid = value.guid;
        if (value.createdOn !== undefined) this.createdOn = value.createdOn;
    }
}

/**
 * Sushi.TestModels.BaseViewModel
 * @extends ViewModel
 */
export class BaseViewModel extends ViewModel {
    value: string = "base";
    override guid: string = "00000000-0000-0000-0000-000000000000";
    base: boolean = true;

    constructor(value: Partial<BaseViewModel> = {}) {
        super(value);

        if (value.value !== undefined) this.value = value.value;
        if (value.guid !== undefined) this.guid = value.guid;
        if (value.base !== undefined) this.base = value.base;
    }
}

/**
 * Sushi.TestModels.InheritedViewModel
 * @extends BaseViewModel
 */
export class InheritedViewModel extends BaseViewModel {

    /**
     * .
     * @type (string)
     */
    override value: string = "override";
    addition: string = "added";

    constructor(value: Partial<InheritedViewModel> = {}) {
        super(value);

        if (value.value !== undefined) this.value = value.value;
        if (value.addition !== undefined) this.addition = value.addition;
    }
}

/**
 * For testing nullable properties.
 * Sushi.TestModels.NullablePropertiesViewModel
 * @extends ViewModel
 */
export class NullablePropertiesViewModel extends ViewModel {

    /**
     * An overridden, nullable Guid identifier.
     * @type (string)
     */
    override guid: string = "00000000-0000-0000-0000-000000000000";

    /**
     * Nullable string w get/set.
     * @type (string | null)
     */
    value2: string | null = null;

    /**
     * Nullable string.
     * @type (string | null)
     */
    value: string | null = null;

    constructor(value: Partial<NullablePropertiesViewModel> = {}) {
        super(value);

        if (value.guid !== undefined) this.guid = value.guid;
        if (value.value2 !== undefined) this.value2 = value.value2;
        if (value.value !== undefined) this.value = value.value;
    }
}

/**
 * The PersonViewModel that represents a Person.
 * Sushi.TestModels.PersonViewModel
 * @extends ViewModel
 */
export class PersonViewModel extends ViewModel {

    /**
     * The Identifier that this Model refers to.
     * @type (string)
     */
    identifier: string = "00000000-0000-0000-0000-000000000000";

    /**
     * The Name of the person.
     * @type (string | null)
     */
    name: string | null = null;

    /**
     * The Surname of the person.
     * @type (string | null)
     */
    surname: string | null = null;

    /**
     * The Gender of the person.
     * @type (Gender | number)
     */
    gender: Gender | number = 1;

    constructor(value: Partial<PersonViewModel> = {}) {
        super(value);

        if (value.identifier !== undefined) this.identifier = value.identifier;
        if (value.name !== undefined) this.name = value.name;
        if (value.surname !== undefined) this.surname = value.surname;
        if (value.gender !== undefined) this.gender = value.gender;
    }
}

/**
 * Represents a Student in a school.
 * Sushi.TestModels.StudentViewModel
 * @extends PersonViewModel
 */
export class StudentViewModel extends PersonViewModel {

    /**
     * What Grade the Student is in.
     * @type (number)
     */
    grade: number = 9;

    /**
     * The name of the School.
     * @type (SchoolViewModel)
     */
    school!: SchoolViewModel;

    constructor(value: Partial<StudentViewModel> = {}) {
        super(value);

        if (value.grade !== undefined) this.grade = value.grade;
        if (value.school !== undefined) this.school = value.school;
    }
}

/**
 * Basic information about a School.
 * Sushi.TestModels.SchoolViewModel
 * @extends ViewModel
 */
export class SchoolViewModel extends ViewModel {

    /**
     * The Name of this SchoolViewModel.
     * @type (string | null)
     */
    name: string | null = null;

    /**
     * The AmountOfStudents of this SchoolViewModel.
     * @type (number)
     */
    amountOfStudents: number = 0;

    /**
     * The Owner of this SchoolViewModel.
     * @type (PersonViewModel)
     */
    owner!: PersonViewModel;

    /**
     * The Address of this SchoolViewModel.
     * @type (string)
     */
    address: string = "";

    /**
     * The ZipCode of this SchoolViewModel.
     * @type (string | null)
     */
    zipCode: string | null = null;

    /**
     * The HouseNumber of this SchoolViewModel.
     * @type (number)
     */
    houseNumber: number = 0;

    /**
     * The HouseNumberAddition of this SchoolViewModel.
     * @type (string | null)
     */
    houseNumberAddition: string | null = null;

    /**
     * The school student aren't doing too great ...
     * @type (number)
     */
    averageGrade: number = 2.6666666666666666666666666667;

    /**
     * The Students of this SchoolViewModel.
     * @type (Array<StudentViewModel>)
     */
    students: Array<StudentViewModel> = [];
    timmy: StudentViewModel = new StudentViewModel();

    constructor(value: Partial<SchoolViewModel> = {}) {
        super(value);

        if (value.name !== undefined) this.name = value.name;
        if (value.amountOfStudents !== undefined) this.amountOfStudents = value.amountOfStudents;
        if (value.owner !== undefined) this.owner = value.owner;
        if (value.address !== undefined) this.address = value.address;
        if (value.zipCode !== undefined) this.zipCode = value.zipCode;
        if (value.houseNumber !== undefined) this.houseNumber = value.houseNumber;
        if (value.houseNumberAddition !== undefined) this.houseNumberAddition = value.houseNumberAddition;
        if (value.averageGrade !== undefined) this.averageGrade = value.averageGrade;
        if (value.students !== undefined) this.students = value.students;
        if (value.timmy !== undefined) this.timmy = value.timmy;
    }
}

/**
 * Simple model to verify complex types.
 * Sushi.TestModels.TypeModel
 * @extends ViewModel
 */
export class TypeModel extends ViewModel {

    /**
     * A nullable boolean.
     * @type (boolean | null)
     */
    nullableBool: boolean | null = null;

    /**
     * A nullable string, defaults to null.
     * @type (string | null)
     */
    nullableString: string | null = null;

    /**
     * .
     * @type (string)
     */
    override guid: string = "00000000-0000-0000-0000-000000000000";

    /**
     * A DateTime instance.
     * @type (string)
     */
    date: string = (new Date()).toISOString();
    student: StudentViewModel = new StudentViewModel();
    students: Array<StudentViewModel> = [];
    studentPerClass: { [key: string]: Array<StudentViewModel> } = {};

    /**
     * A readonly string.
     * @type (string)
     */
    readonly readonlyString: string = "readonly";

    constructor(value: Partial<TypeModel> = {}) {
        super(value);

        if (value.nullableBool !== undefined) this.nullableBool = value.nullableBool;
        if (value.nullableString !== undefined) this.nullableString = value.nullableString;
        if (value.guid !== undefined) this.guid = value.guid;
        if (value.date !== undefined) this.date = value.date;
        if (value.student !== undefined) this.student = value.student;
        if (value.students !== undefined) this.students = value.students;
        if (value.studentPerClass !== undefined) this.studentPerClass = value.studentPerClass;
    }
}


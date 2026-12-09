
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
export interface ConstrainedGeneric<T> {

    /**
     * The generic value.
     * @type (T)
     */
    data: T;

    /**
     * Another field.
     * @type (string | null)
     */
    name: string | null;
}

/**
 * A class with const values.
 * Sushi.TestModels.ConstValues
 */
export interface ConstValues {
}

/**
 * Another Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericComplexStandalone`2
 * @template {any} TFirst
 * @template {any} TSecond
 */
export interface GenericComplexStandalone<TFirst, TSecond> {

    /**
     * The first list of values.
     * @type (Array<TFirst>)
     */
    first: Array<TFirst>;

    /**
     * The second list of values.
     * @type (Array<TSecond>)
     */
    second: Array<TSecond>;

    /**
     * The total amount of available entries.
     * @type (number)
     */
    totalAmount: number;
}

/**
 * A Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericStandalone`1
 * @template {any} TEntry
 */
export interface GenericStandalone<TEntry> {

    /**
     * The list of values.
     * @type (Array<TEntry>)
     */
    values: Array<TEntry>;

    /**
     * The total amount of available entries.
     * @type (number)
     */
    totalAmount: number;
}

/**
 * .
 * Sushi.TestModels.ScriptModel
 */
export interface ScriptModel {
}

/**
 * The view model base class.
 * Sushi.TestModels.ViewModel
 * @extends ScriptModel
 */
export interface ViewModel extends ScriptModel {

    /**
     * The view model identifier.
     * @type (string)
     */
    guid: string;

    /**
     * When this view model was created.
     * @type (string)
     */
    createdOn: string;
}

/**
 * Sushi.TestModels.BaseViewModel
 * @extends ViewModel
 */
export interface BaseViewModel extends ViewModel {
    value: string;
    guid: string;
    base: boolean;
}

/**
 * Sushi.TestModels.InheritedViewModel
 * @extends BaseViewModel
 */
export interface InheritedViewModel extends BaseViewModel {

    /**
     * .
     * @type (string)
     */
    value: string;
    addition: string;
}

/**
 * For testing nullable properties.
 * Sushi.TestModels.NullablePropertiesViewModel
 * @extends ViewModel
 */
export interface NullablePropertiesViewModel extends ViewModel {

    /**
     * An overridden, nullable Guid identifier.
     * @type (string)
     */
    guid: string;

    /**
     * Nullable string w get/set.
     * @type (string | null)
     */
    value2: string | null;

    /**
     * Nullable string.
     * @type (string | null)
     */
    value: string | null;
}

/**
 * The PersonViewModel that represents a Person.
 * Sushi.TestModels.PersonViewModel
 * @extends ViewModel
 */
export interface PersonViewModel extends ViewModel {

    /**
     * The Identifier that this Model refers to.
     * @type (string)
     */
    identifier: string;

    /**
     * The Name of the person.
     * @type (string | null)
     */
    name: string | null;

    /**
     * The Surname of the person.
     * @type (string | null)
     */
    surname: string | null;

    /**
     * The Gender of the person.
     * @type (Gender | number)
     */
    gender: Gender | number;
}

/**
 * Represents a Student in a school.
 * Sushi.TestModels.StudentViewModel
 * @extends PersonViewModel
 */
export interface StudentViewModel extends PersonViewModel {

    /**
     * What Grade the Student is in.
     * @type (number)
     */
    grade: number;

    /**
     * The name of the School.
     * @type (SchoolViewModel)
     */
    school: SchoolViewModel;
}

/**
 * Basic information about a School.
 * Sushi.TestModels.SchoolViewModel
 * @extends ViewModel
 */
export interface SchoolViewModel extends ViewModel {

    /**
     * The Name of this SchoolViewModel.
     * @type (string | null)
     */
    name: string | null;

    /**
     * The AmountOfStudents of this SchoolViewModel.
     * @type (number)
     */
    amountOfStudents: number;

    /**
     * The Owner of this SchoolViewModel.
     * @type (PersonViewModel)
     */
    owner: PersonViewModel;

    /**
     * The Address of this SchoolViewModel.
     * @type (string)
     */
    address: string;

    /**
     * The ZipCode of this SchoolViewModel.
     * @type (string | null)
     */
    zipCode: string | null;

    /**
     * The HouseNumber of this SchoolViewModel.
     * @type (number)
     */
    houseNumber: number;

    /**
     * The HouseNumberAddition of this SchoolViewModel.
     * @type (string | null)
     */
    houseNumberAddition: string | null;

    /**
     * The school student aren't doing too great ...
     * @type (number)
     */
    averageGrade: number;

    /**
     * The Students of this SchoolViewModel.
     * @type (Array<StudentViewModel>)
     */
    students: Array<StudentViewModel>;
    timmy: StudentViewModel;
}

/**
 * Simple model to verify complex types.
 * Sushi.TestModels.TypeModel
 * @extends ViewModel
 */
export interface TypeModel extends ViewModel {

    /**
     * A nullable boolean.
     * @type (boolean | null)
     */
    nullableBool: boolean | null;

    /**
     * A nullable string, defaults to null.
     * @type (string | null)
     */
    nullableString: string | null;

    /**
     * .
     * @type (string)
     */
    guid: string;

    /**
     * A DateTime instance.
     * @type (string)
     */
    date: string;
    student: StudentViewModel;
    students: Array<StudentViewModel>;
    studentPerClass: { [key: string]: Array<StudentViewModel> };

    /**
     * A readonly string.
     * @type (string)
     */
    readonly readonlyString: string;
}


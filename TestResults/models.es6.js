/**
 * Another Generic class with a constraint.
 * Sushi.TestModels.ConstrainedGeneric`1
 * @template {any} T
 */
export class ConstrainedGeneric {

    /**
     * The generic value.
     */
    Data;

    /**
     * Another field.
     */
    Name;

    constructor(value) {
        if (!(value instanceof Object))
            return;

        this.data = value.data;
        this.name = value.name;
    }
    static mapFrom(obj) {
        return Object.assign(new ConstrainedGeneric(), obj);
    }
}

/**
 * A class with const values.
 * Sushi.TestModels.ConstValues
 */
export class ConstValues {

    /**
     * A Static value.
     */
    Static;

    /**
     * The First value.
     */
    First;

    /**
     * The Last value.
     */
    Last;

    constructor(value) {
        if (!(value instanceof Object))
            return;

        this.static = value.static;
        this.first = value.first;
        this.last = value.last;
    }
    static mapFrom(obj) {
        return Object.assign(new ConstValues(), obj);
    }
}

/**
 * Another Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericComplexStandalone`2
 * @template {any} TFirst
 * @template {any} TSecond
 */
export class GenericComplexStandalone {

    /**
     * The first list of values.
     */
    First;

    /**
     * The second list of values.
     */
    Second;

    /**
     * The total amount of available entries.
     */
    TotalAmount;

    constructor(value) {
        if (!(value instanceof Object))
            return;

        this.first = value.first;
        this.second = value.second;
        this.totalAmount = value.totalAmount;
    }
    static mapFrom(obj) {
        return Object.assign(new GenericComplexStandalone(), obj);
    }
}

/**
 * A Generic class for a collection and a total amount of available entries.
 * Sushi.TestModels.GenericStandalone`1
 * @template {any} TEntry
 */
export class GenericStandalone {

    /**
     * The list of values.
     */
    Values;

    /**
     * The total amount of available entries.
     */
    TotalAmount;

    constructor(value) {
        if (!(value instanceof Object))
            return;

        this.values = value.values;
        this.totalAmount = value.totalAmount;
    }
    static mapFrom(obj) {
        return Object.assign(new GenericStandalone(), obj);
    }
}

/**
 * .
 * Sushi.TestModels.ScriptModel
 */
export class ScriptModel {

    constructor(value) {
        if (!(value instanceof Object))
            return;

    }
    static mapFrom(obj) {
        return Object.assign(new ScriptModel(), obj);
    }
}

/**
 * The view model base class.
 * Sushi.TestModels.ViewModel
 * @extends ScriptModel
 */
export class ViewModel extends ScriptModel {

    /**
     * The view model identifier.
     */
    Guid;

    /**
     * When this view model was created.
     */
    CreatedOn;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.guid = value.guid;
        this.createdOn = value.createdOn;
    }
    static mapFrom(obj) {
        return Object.assign(new ViewModel(), obj);
    }
}

/**
 * Sushi.TestModels.BaseViewModel
 * @extends ViewModel
 */
export class BaseViewModel extends ViewModel {
    Value;
    Guid;
    Base;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.value = value.value;
        this.guid = value.guid;
        this.base = value.base;
    }
    static mapFrom(obj) {
        return Object.assign(new BaseViewModel(), obj);
    }
}

/**
 * Sushi.TestModels.InheritedViewModel
 * @extends BaseViewModel
 */
export class InheritedViewModel extends BaseViewModel {

    /**
     * .
     */
    Value;
    Addition;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.value = value.value;
        this.addition = value.addition;
    }
    static mapFrom(obj) {
        return Object.assign(new InheritedViewModel(), obj);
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
     */
    Guid;

    /**
     * Nullable string w get/set.
     */
    Value2;

    /**
     * Nullable string.
     */
    Value;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.guid = value.guid;
        this.value2 = value.value2;
        this.value = value.value;
    }
    static mapFrom(obj) {
        return Object.assign(new NullablePropertiesViewModel(), obj);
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
     */
    Identifier;

    /**
     * The Name of the person.
     */
    Name;

    /**
     * The Surname of the person.
     */
    Surname;

    /**
     * The Gender of the person.
     */
    Gender;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.identifier = value.identifier;
        this.name = value.name;
        this.surname = value.surname;
        this.gender = value.gender;
    }
    static mapFrom(obj) {
        return Object.assign(new PersonViewModel(), obj);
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
     */
    Grade;

    /**
     * The name of the School.
     */
    School;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.grade = value.grade;
        this.school = value.school;
    }
    static mapFrom(obj) {
        return Object.assign(new StudentViewModel(), obj);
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
     */
    Name;

    /**
     * The AmountOfStudents of this SchoolViewModel.
     */
    AmountOfStudents;

    /**
     * The Owner of this SchoolViewModel.
     */
    Owner;

    /**
     * The Address of this SchoolViewModel.
     */
    Address;

    /**
     * The ZipCode of this SchoolViewModel.
     */
    ZipCode;

    /**
     * The HouseNumber of this SchoolViewModel.
     */
    HouseNumber;

    /**
     * The HouseNumberAddition of this SchoolViewModel.
     */
    HouseNumberAddition;

    /**
     * The school student aren't doing too great ...
     */
    AverageGrade;

    /**
     * The Students of this SchoolViewModel.
     */
    Students;
    Timmy;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.name = value.name;
        this.amountOfStudents = value.amountOfStudents;
        this.owner = value.owner;
        this.address = value.address;
        this.zipCode = value.zipCode;
        this.houseNumber = value.houseNumber;
        this.houseNumberAddition = value.houseNumberAddition;
        this.averageGrade = value.averageGrade;
        this.students = value.students;
        this.timmy = value.timmy;
    }
    static mapFrom(obj) {
        return Object.assign(new SchoolViewModel(), obj);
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
     */
    NullableBool;

    /**
     * A nullable string, defaults to null.
     */
    NullableString;

    /**
     * .
     */
    Guid;

    /**
     * A DateTime instance.
     */
    Date;
    Student;
    Students;
    StudentPerClass;

    /**
     * A readonly string.
     */
    ReadonlyString;

    constructor(value) {
        super(value);

        if (!(value instanceof Object))
            return;

        this.nullableBool = value.nullableBool;
        this.nullableString = value.nullableString;
        this.guid = value.guid;
        this.date = value.date;
        this.student = value.student;
        this.students = value.students;
        this.studentPerClass = value.studentPerClass;
        this.readonlyString = value.readonlyString;
    }
    static mapFrom(obj) {
        return Object.assign(new TypeModel(), obj);
    }
}


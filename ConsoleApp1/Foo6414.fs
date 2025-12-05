namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6414 =
    | Foo of Foo6413
    | Bar

[<RequireQualifiedAccess>]
module Foo6414 =
    let foo: Foo6414 = Foo6414.Foo Foo6413.foo

    let tryGetFoo (foo: Foo6414) : Foo6413 option =
        match foo with
        | Foo6414.Foo foo -> Some foo
        | Foo6414.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6201 =
    | Foo of Foo6200
    | Bar

[<RequireQualifiedAccess>]
module Foo6201 =
    let foo: Foo6201 = Foo6201.Foo Foo6200.foo

    let tryGetFoo (foo: Foo6201) : Foo6200 option =
        match foo with
        | Foo6201.Foo foo -> Some foo
        | Foo6201.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6497 =
    | Foo of Foo6496
    | Bar

[<RequireQualifiedAccess>]
module Foo6497 =
    let foo: Foo6497 = Foo6497.Foo Foo6496.foo

    let tryGetFoo (foo: Foo6497) : Foo6496 option =
        match foo with
        | Foo6497.Foo foo -> Some foo
        | Foo6497.Bar -> None

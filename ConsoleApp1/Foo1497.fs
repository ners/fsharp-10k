namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1497 =
    | Foo of Foo1496
    | Bar

[<RequireQualifiedAccess>]
module Foo1497 =
    let foo: Foo1497 = Foo1497.Foo Foo1496.foo

    let tryGetFoo (foo: Foo1497) : Foo1496 option =
        match foo with
        | Foo1497.Foo foo -> Some foo
        | Foo1497.Bar -> None

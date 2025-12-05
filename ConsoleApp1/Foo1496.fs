namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1496 =
    | Foo of Foo1495
    | Bar

[<RequireQualifiedAccess>]
module Foo1496 =
    let foo: Foo1496 = Foo1496.Foo Foo1495.foo

    let tryGetFoo (foo: Foo1496) : Foo1495 option =
        match foo with
        | Foo1496.Foo foo -> Some foo
        | Foo1496.Bar -> None

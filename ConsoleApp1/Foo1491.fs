namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1491 =
    | Foo of Foo1490
    | Bar

[<RequireQualifiedAccess>]
module Foo1491 =
    let foo: Foo1491 = Foo1491.Foo Foo1490.foo

    let tryGetFoo (foo: Foo1491) : Foo1490 option =
        match foo with
        | Foo1491.Foo foo -> Some foo
        | Foo1491.Bar -> None

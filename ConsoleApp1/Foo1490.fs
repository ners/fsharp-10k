namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1490 =
    | Foo of Foo1489
    | Bar

[<RequireQualifiedAccess>]
module Foo1490 =
    let foo: Foo1490 = Foo1490.Foo Foo1489.foo

    let tryGetFoo (foo: Foo1490) : Foo1489 option =
        match foo with
        | Foo1490.Foo foo -> Some foo
        | Foo1490.Bar -> None

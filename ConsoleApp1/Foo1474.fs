namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1474 =
    | Foo of Foo1473
    | Bar

[<RequireQualifiedAccess>]
module Foo1474 =
    let foo: Foo1474 = Foo1474.Foo Foo1473.foo

    let tryGetFoo (foo: Foo1474) : Foo1473 option =
        match foo with
        | Foo1474.Foo foo -> Some foo
        | Foo1474.Bar -> None

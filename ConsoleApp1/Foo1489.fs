namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1489 =
    | Foo of Foo1488
    | Bar

[<RequireQualifiedAccess>]
module Foo1489 =
    let foo: Foo1489 = Foo1489.Foo Foo1488.foo

    let tryGetFoo (foo: Foo1489) : Foo1488 option =
        match foo with
        | Foo1489.Foo foo -> Some foo
        | Foo1489.Bar -> None

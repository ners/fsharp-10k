namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1488 =
    | Foo of Foo1487
    | Bar

[<RequireQualifiedAccess>]
module Foo1488 =
    let foo: Foo1488 = Foo1488.Foo Foo1487.foo

    let tryGetFoo (foo: Foo1488) : Foo1487 option =
        match foo with
        | Foo1488.Foo foo -> Some foo
        | Foo1488.Bar -> None

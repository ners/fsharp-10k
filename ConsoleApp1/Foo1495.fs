namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1495 =
    | Foo of Foo1494
    | Bar

[<RequireQualifiedAccess>]
module Foo1495 =
    let foo: Foo1495 = Foo1495.Foo Foo1494.foo

    let tryGetFoo (foo: Foo1495) : Foo1494 option =
        match foo with
        | Foo1495.Foo foo -> Some foo
        | Foo1495.Bar -> None

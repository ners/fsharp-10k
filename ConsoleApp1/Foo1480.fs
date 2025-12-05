namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1480 =
    | Foo of Foo1479
    | Bar

[<RequireQualifiedAccess>]
module Foo1480 =
    let foo: Foo1480 = Foo1480.Foo Foo1479.foo

    let tryGetFoo (foo: Foo1480) : Foo1479 option =
        match foo with
        | Foo1480.Foo foo -> Some foo
        | Foo1480.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1572 =
    | Foo of Foo1571
    | Bar

[<RequireQualifiedAccess>]
module Foo1572 =
    let foo: Foo1572 = Foo1572.Foo Foo1571.foo

    let tryGetFoo (foo: Foo1572) : Foo1571 option =
        match foo with
        | Foo1572.Foo foo -> Some foo
        | Foo1572.Bar -> None

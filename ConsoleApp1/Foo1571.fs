namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1571 =
    | Foo of Foo1570
    | Bar

[<RequireQualifiedAccess>]
module Foo1571 =
    let foo: Foo1571 = Foo1571.Foo Foo1570.foo

    let tryGetFoo (foo: Foo1571) : Foo1570 option =
        match foo with
        | Foo1571.Foo foo -> Some foo
        | Foo1571.Bar -> None

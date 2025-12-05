namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1656 =
    | Foo of Foo1655
    | Bar

[<RequireQualifiedAccess>]
module Foo1656 =
    let foo: Foo1656 = Foo1656.Foo Foo1655.foo

    let tryGetFoo (foo: Foo1656) : Foo1655 option =
        match foo with
        | Foo1656.Foo foo -> Some foo
        | Foo1656.Bar -> None

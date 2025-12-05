namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1762 =
    | Foo of Foo1761
    | Bar

[<RequireQualifiedAccess>]
module Foo1762 =
    let foo: Foo1762 = Foo1762.Foo Foo1761.foo

    let tryGetFoo (foo: Foo1762) : Foo1761 option =
        match foo with
        | Foo1762.Foo foo -> Some foo
        | Foo1762.Bar -> None

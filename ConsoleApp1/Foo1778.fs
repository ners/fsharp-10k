namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1778 =
    | Foo of Foo1777
    | Bar

[<RequireQualifiedAccess>]
module Foo1778 =
    let foo: Foo1778 = Foo1778.Foo Foo1777.foo

    let tryGetFoo (foo: Foo1778) : Foo1777 option =
        match foo with
        | Foo1778.Foo foo -> Some foo
        | Foo1778.Bar -> None

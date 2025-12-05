namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1779 =
    | Foo of Foo1778
    | Bar

[<RequireQualifiedAccess>]
module Foo1779 =
    let foo: Foo1779 = Foo1779.Foo Foo1778.foo

    let tryGetFoo (foo: Foo1779) : Foo1778 option =
        match foo with
        | Foo1779.Foo foo -> Some foo
        | Foo1779.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1632 =
    | Foo of Foo1631
    | Bar

[<RequireQualifiedAccess>]
module Foo1632 =
    let foo: Foo1632 = Foo1632.Foo Foo1631.foo

    let tryGetFoo (foo: Foo1632) : Foo1631 option =
        match foo with
        | Foo1632.Foo foo -> Some foo
        | Foo1632.Bar -> None

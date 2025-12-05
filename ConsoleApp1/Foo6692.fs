namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6692 =
    | Foo of Foo6691
    | Bar

[<RequireQualifiedAccess>]
module Foo6692 =
    let foo: Foo6692 = Foo6692.Foo Foo6691.foo

    let tryGetFoo (foo: Foo6692) : Foo6691 option =
        match foo with
        | Foo6692.Foo foo -> Some foo
        | Foo6692.Bar -> None

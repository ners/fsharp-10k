namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9692 =
    | Foo of Foo9691
    | Bar

[<RequireQualifiedAccess>]
module Foo9692 =
    let foo: Foo9692 = Foo9692.Foo Foo9691.foo

    let tryGetFoo (foo: Foo9692) : Foo9691 option =
        match foo with
        | Foo9692.Foo foo -> Some foo
        | Foo9692.Bar -> None

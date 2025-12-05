namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9693 =
    | Foo of Foo9692
    | Bar

[<RequireQualifiedAccess>]
module Foo9693 =
    let foo: Foo9693 = Foo9693.Foo Foo9692.foo

    let tryGetFoo (foo: Foo9693) : Foo9692 option =
        match foo with
        | Foo9693.Foo foo -> Some foo
        | Foo9693.Bar -> None

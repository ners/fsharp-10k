namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6693 =
    | Foo of Foo6692
    | Bar

[<RequireQualifiedAccess>]
module Foo6693 =
    let foo: Foo6693 = Foo6693.Foo Foo6692.foo

    let tryGetFoo (foo: Foo6693) : Foo6692 option =
        match foo with
        | Foo6693.Foo foo -> Some foo
        | Foo6693.Bar -> None

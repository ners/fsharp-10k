namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo692 =
    | Foo of Foo691
    | Bar

[<RequireQualifiedAccess>]
module Foo692 =
    let foo: Foo692 = Foo692.Foo Foo691.foo

    let tryGetFoo (foo: Foo692) : Foo691 option =
        match foo with
        | Foo692.Foo foo -> Some foo
        | Foo692.Bar -> None

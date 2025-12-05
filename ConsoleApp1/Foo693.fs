namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo693 =
    | Foo of Foo692
    | Bar

[<RequireQualifiedAccess>]
module Foo693 =
    let foo: Foo693 = Foo693.Foo Foo692.foo

    let tryGetFoo (foo: Foo693) : Foo692 option =
        match foo with
        | Foo693.Foo foo -> Some foo
        | Foo693.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo69 =
    | Foo of Foo68
    | Bar

[<RequireQualifiedAccess>]
module Foo69 =
    let foo: Foo69 = Foo69.Foo Foo68.foo

    let tryGetFoo (foo: Foo69) : Foo68 option =
        match foo with
        | Foo69.Foo foo -> Some foo
        | Foo69.Bar -> None

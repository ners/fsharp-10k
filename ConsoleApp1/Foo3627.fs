namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3627 =
    | Foo of Foo3626
    | Bar

[<RequireQualifiedAccess>]
module Foo3627 =
    let foo: Foo3627 = Foo3627.Foo Foo3626.foo

    let tryGetFoo (foo: Foo3627) : Foo3626 option =
        match foo with
        | Foo3627.Foo foo -> Some foo
        | Foo3627.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3385 =
    | Foo of Foo3384
    | Bar

[<RequireQualifiedAccess>]
module Foo3385 =
    let foo: Foo3385 = Foo3385.Foo Foo3384.foo

    let tryGetFoo (foo: Foo3385) : Foo3384 option =
        match foo with
        | Foo3385.Foo foo -> Some foo
        | Foo3385.Bar -> None

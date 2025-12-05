namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3046 =
    | Foo of Foo3045
    | Bar

[<RequireQualifiedAccess>]
module Foo3046 =
    let foo: Foo3046 = Foo3046.Foo Foo3045.foo

    let tryGetFoo (foo: Foo3046) : Foo3045 option =
        match foo with
        | Foo3046.Foo foo -> Some foo
        | Foo3046.Bar -> None

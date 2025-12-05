namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9303 =
    | Foo of Foo9302
    | Bar

[<RequireQualifiedAccess>]
module Foo9303 =
    let foo: Foo9303 = Foo9303.Foo Foo9302.foo

    let tryGetFoo (foo: Foo9303) : Foo9302 option =
        match foo with
        | Foo9303.Foo foo -> Some foo
        | Foo9303.Bar -> None

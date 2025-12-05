namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9304 =
    | Foo of Foo9303
    | Bar

[<RequireQualifiedAccess>]
module Foo9304 =
    let foo: Foo9304 = Foo9304.Foo Foo9303.foo

    let tryGetFoo (foo: Foo9304) : Foo9303 option =
        match foo with
        | Foo9304.Foo foo -> Some foo
        | Foo9304.Bar -> None

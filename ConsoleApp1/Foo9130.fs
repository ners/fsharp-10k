namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9130 =
    | Foo of Foo9129
    | Bar

[<RequireQualifiedAccess>]
module Foo9130 =
    let foo: Foo9130 = Foo9130.Foo Foo9129.foo

    let tryGetFoo (foo: Foo9130) : Foo9129 option =
        match foo with
        | Foo9130.Foo foo -> Some foo
        | Foo9130.Bar -> None

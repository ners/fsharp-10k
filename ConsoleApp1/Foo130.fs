namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo130 =
    | Foo of Foo129
    | Bar

[<RequireQualifiedAccess>]
module Foo130 =
    let foo: Foo130 = Foo130.Foo Foo129.foo

    let tryGetFoo (foo: Foo130) : Foo129 option =
        match foo with
        | Foo130.Foo foo -> Some foo
        | Foo130.Bar -> None

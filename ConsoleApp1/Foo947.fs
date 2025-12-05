namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo947 =
    | Foo of Foo946
    | Bar

[<RequireQualifiedAccess>]
module Foo947 =
    let foo: Foo947 = Foo947.Foo Foo946.foo

    let tryGetFoo (foo: Foo947) : Foo946 option =
        match foo with
        | Foo947.Foo foo -> Some foo
        | Foo947.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6431 =
    | Foo of Foo6430
    | Bar

[<RequireQualifiedAccess>]
module Foo6431 =
    let foo: Foo6431 = Foo6431.Foo Foo6430.foo

    let tryGetFoo (foo: Foo6431) : Foo6430 option =
        match foo with
        | Foo6431.Foo foo -> Some foo
        | Foo6431.Bar -> None

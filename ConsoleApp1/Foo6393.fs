namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6393 =
    | Foo of Foo6392
    | Bar

[<RequireQualifiedAccess>]
module Foo6393 =
    let foo: Foo6393 = Foo6393.Foo Foo6392.foo

    let tryGetFoo (foo: Foo6393) : Foo6392 option =
        match foo with
        | Foo6393.Foo foo -> Some foo
        | Foo6393.Bar -> None

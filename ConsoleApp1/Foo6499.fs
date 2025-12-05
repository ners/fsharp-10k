namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6499 =
    | Foo of Foo6498
    | Bar

[<RequireQualifiedAccess>]
module Foo6499 =
    let foo: Foo6499 = Foo6499.Foo Foo6498.foo

    let tryGetFoo (foo: Foo6499) : Foo6498 option =
        match foo with
        | Foo6499.Foo foo -> Some foo
        | Foo6499.Bar -> None

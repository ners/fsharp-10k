namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6669 =
    | Foo of Foo6668
    | Bar

[<RequireQualifiedAccess>]
module Foo6669 =
    let foo: Foo6669 = Foo6669.Foo Foo6668.foo

    let tryGetFoo (foo: Foo6669) : Foo6668 option =
        match foo with
        | Foo6669.Foo foo -> Some foo
        | Foo6669.Bar -> None

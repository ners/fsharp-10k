namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6701 =
    | Foo of Foo6700
    | Bar

[<RequireQualifiedAccess>]
module Foo6701 =
    let foo: Foo6701 = Foo6701.Foo Foo6700.foo

    let tryGetFoo (foo: Foo6701) : Foo6700 option =
        match foo with
        | Foo6701.Foo foo -> Some foo
        | Foo6701.Bar -> None

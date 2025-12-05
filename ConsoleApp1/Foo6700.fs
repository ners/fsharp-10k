namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6700 =
    | Foo of Foo6699
    | Bar

[<RequireQualifiedAccess>]
module Foo6700 =
    let foo: Foo6700 = Foo6700.Foo Foo6699.foo

    let tryGetFoo (foo: Foo6700) : Foo6699 option =
        match foo with
        | Foo6700.Foo foo -> Some foo
        | Foo6700.Bar -> None

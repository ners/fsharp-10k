namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6873 =
    | Foo of Foo6872
    | Bar

[<RequireQualifiedAccess>]
module Foo6873 =
    let foo: Foo6873 = Foo6873.Foo Foo6872.foo

    let tryGetFoo (foo: Foo6873) : Foo6872 option =
        match foo with
        | Foo6873.Foo foo -> Some foo
        | Foo6873.Bar -> None

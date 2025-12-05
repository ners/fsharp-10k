namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6970 =
    | Foo of Foo6969
    | Bar

[<RequireQualifiedAccess>]
module Foo6970 =
    let foo: Foo6970 = Foo6970.Foo Foo6969.foo

    let tryGetFoo (foo: Foo6970) : Foo6969 option =
        match foo with
        | Foo6970.Foo foo -> Some foo
        | Foo6970.Bar -> None

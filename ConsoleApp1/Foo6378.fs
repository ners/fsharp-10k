namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6378 =
    | Foo of Foo6377
    | Bar

[<RequireQualifiedAccess>]
module Foo6378 =
    let foo: Foo6378 = Foo6378.Foo Foo6377.foo

    let tryGetFoo (foo: Foo6378) : Foo6377 option =
        match foo with
        | Foo6378.Foo foo -> Some foo
        | Foo6378.Bar -> None

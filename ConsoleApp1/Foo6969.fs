namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6969 =
    | Foo of Foo6968
    | Bar

[<RequireQualifiedAccess>]
module Foo6969 =
    let foo: Foo6969 = Foo6969.Foo Foo6968.foo

    let tryGetFoo (foo: Foo6969) : Foo6968 option =
        match foo with
        | Foo6969.Foo foo -> Some foo
        | Foo6969.Bar -> None

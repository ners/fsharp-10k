namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6127 =
    | Foo of Foo6126
    | Bar

[<RequireQualifiedAccess>]
module Foo6127 =
    let foo: Foo6127 = Foo6127.Foo Foo6126.foo

    let tryGetFoo (foo: Foo6127) : Foo6126 option =
        match foo with
        | Foo6127.Foo foo -> Some foo
        | Foo6127.Bar -> None

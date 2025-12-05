namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6128 =
    | Foo of Foo6127
    | Bar

[<RequireQualifiedAccess>]
module Foo6128 =
    let foo: Foo6128 = Foo6128.Foo Foo6127.foo

    let tryGetFoo (foo: Foo6128) : Foo6127 option =
        match foo with
        | Foo6128.Foo foo -> Some foo
        | Foo6128.Bar -> None

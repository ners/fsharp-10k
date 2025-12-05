namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6243 =
    | Foo of Foo6242
    | Bar

[<RequireQualifiedAccess>]
module Foo6243 =
    let foo: Foo6243 = Foo6243.Foo Foo6242.foo

    let tryGetFoo (foo: Foo6243) : Foo6242 option =
        match foo with
        | Foo6243.Foo foo -> Some foo
        | Foo6243.Bar -> None

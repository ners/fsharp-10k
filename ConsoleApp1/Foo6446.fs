namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6446 =
    | Foo of Foo6445
    | Bar

[<RequireQualifiedAccess>]
module Foo6446 =
    let foo: Foo6446 = Foo6446.Foo Foo6445.foo

    let tryGetFoo (foo: Foo6446) : Foo6445 option =
        match foo with
        | Foo6446.Foo foo -> Some foo
        | Foo6446.Bar -> None

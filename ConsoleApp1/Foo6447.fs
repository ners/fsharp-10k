namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6447 =
    | Foo of Foo6446
    | Bar

[<RequireQualifiedAccess>]
module Foo6447 =
    let foo: Foo6447 = Foo6447.Foo Foo6446.foo

    let tryGetFoo (foo: Foo6447) : Foo6446 option =
        match foo with
        | Foo6447.Foo foo -> Some foo
        | Foo6447.Bar -> None

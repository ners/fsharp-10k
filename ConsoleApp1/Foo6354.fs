namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6354 =
    | Foo of Foo6353
    | Bar

[<RequireQualifiedAccess>]
module Foo6354 =
    let foo: Foo6354 = Foo6354.Foo Foo6353.foo

    let tryGetFoo (foo: Foo6354) : Foo6353 option =
        match foo with
        | Foo6354.Foo foo -> Some foo
        | Foo6354.Bar -> None

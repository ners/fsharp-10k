namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5091 =
    | Foo of Foo5090
    | Bar

[<RequireQualifiedAccess>]
module Foo5091 =
    let foo: Foo5091 = Foo5091.Foo Foo5090.foo

    let tryGetFoo (foo: Foo5091) : Foo5090 option =
        match foo with
        | Foo5091.Foo foo -> Some foo
        | Foo5091.Bar -> None

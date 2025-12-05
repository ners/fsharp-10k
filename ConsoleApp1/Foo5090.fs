namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5090 =
    | Foo of Foo5089
    | Bar

[<RequireQualifiedAccess>]
module Foo5090 =
    let foo: Foo5090 = Foo5090.Foo Foo5089.foo

    let tryGetFoo (foo: Foo5090) : Foo5089 option =
        match foo with
        | Foo5090.Foo foo -> Some foo
        | Foo5090.Bar -> None

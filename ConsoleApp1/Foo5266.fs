namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5266 =
    | Foo of Foo5265
    | Bar

[<RequireQualifiedAccess>]
module Foo5266 =
    let foo: Foo5266 = Foo5266.Foo Foo5265.foo

    let tryGetFoo (foo: Foo5266) : Foo5265 option =
        match foo with
        | Foo5266.Foo foo -> Some foo
        | Foo5266.Bar -> None

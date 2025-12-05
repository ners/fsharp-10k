namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5267 =
    | Foo of Foo5266
    | Bar

[<RequireQualifiedAccess>]
module Foo5267 =
    let foo: Foo5267 = Foo5267.Foo Foo5266.foo

    let tryGetFoo (foo: Foo5267) : Foo5266 option =
        match foo with
        | Foo5267.Foo foo -> Some foo
        | Foo5267.Bar -> None

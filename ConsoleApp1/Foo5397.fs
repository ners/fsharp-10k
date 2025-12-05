namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5397 =
    | Foo of Foo5396
    | Bar

[<RequireQualifiedAccess>]
module Foo5397 =
    let foo: Foo5397 = Foo5397.Foo Foo5396.foo

    let tryGetFoo (foo: Foo5397) : Foo5396 option =
        match foo with
        | Foo5397.Foo foo -> Some foo
        | Foo5397.Bar -> None

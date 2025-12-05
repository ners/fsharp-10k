namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5135 =
    | Foo of Foo5134
    | Bar

[<RequireQualifiedAccess>]
module Foo5135 =
    let foo: Foo5135 = Foo5135.Foo Foo5134.foo

    let tryGetFoo (foo: Foo5135) : Foo5134 option =
        match foo with
        | Foo5135.Foo foo -> Some foo
        | Foo5135.Bar -> None

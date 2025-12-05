namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5648 =
    | Foo of Foo5647
    | Bar

[<RequireQualifiedAccess>]
module Foo5648 =
    let foo: Foo5648 = Foo5648.Foo Foo5647.foo

    let tryGetFoo (foo: Foo5648) : Foo5647 option =
        match foo with
        | Foo5648.Foo foo -> Some foo
        | Foo5648.Bar -> None

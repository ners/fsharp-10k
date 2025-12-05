namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5293 =
    | Foo of Foo5292
    | Bar

[<RequireQualifiedAccess>]
module Foo5293 =
    let foo: Foo5293 = Foo5293.Foo Foo5292.foo

    let tryGetFoo (foo: Foo5293) : Foo5292 option =
        match foo with
        | Foo5293.Foo foo -> Some foo
        | Foo5293.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5179 =
    | Foo of Foo5178
    | Bar

[<RequireQualifiedAccess>]
module Foo5179 =
    let foo: Foo5179 = Foo5179.Foo Foo5178.foo

    let tryGetFoo (foo: Foo5179) : Foo5178 option =
        match foo with
        | Foo5179.Foo foo -> Some foo
        | Foo5179.Bar -> None

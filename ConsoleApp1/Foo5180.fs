namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5180 =
    | Foo of Foo5179
    | Bar

[<RequireQualifiedAccess>]
module Foo5180 =
    let foo: Foo5180 = Foo5180.Foo Foo5179.foo

    let tryGetFoo (foo: Foo5180) : Foo5179 option =
        match foo with
        | Foo5180.Foo foo -> Some foo
        | Foo5180.Bar -> None

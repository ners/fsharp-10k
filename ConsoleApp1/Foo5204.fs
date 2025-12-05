namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5204 =
    | Foo of Foo5203
    | Bar

[<RequireQualifiedAccess>]
module Foo5204 =
    let foo: Foo5204 = Foo5204.Foo Foo5203.foo

    let tryGetFoo (foo: Foo5204) : Foo5203 option =
        match foo with
        | Foo5204.Foo foo -> Some foo
        | Foo5204.Bar -> None

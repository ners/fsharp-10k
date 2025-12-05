namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5205 =
    | Foo of Foo5204
    | Bar

[<RequireQualifiedAccess>]
module Foo5205 =
    let foo: Foo5205 = Foo5205.Foo Foo5204.foo

    let tryGetFoo (foo: Foo5205) : Foo5204 option =
        match foo with
        | Foo5205.Foo foo -> Some foo
        | Foo5205.Bar -> None

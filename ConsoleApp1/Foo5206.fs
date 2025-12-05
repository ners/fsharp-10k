namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5206 =
    | Foo of Foo5205
    | Bar

[<RequireQualifiedAccess>]
module Foo5206 =
    let foo: Foo5206 = Foo5206.Foo Foo5205.foo

    let tryGetFoo (foo: Foo5206) : Foo5205 option =
        match foo with
        | Foo5206.Foo foo -> Some foo
        | Foo5206.Bar -> None

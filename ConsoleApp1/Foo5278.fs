namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5278 =
    | Foo of Foo5277
    | Bar

[<RequireQualifiedAccess>]
module Foo5278 =
    let foo: Foo5278 = Foo5278.Foo Foo5277.foo

    let tryGetFoo (foo: Foo5278) : Foo5277 option =
        match foo with
        | Foo5278.Foo foo -> Some foo
        | Foo5278.Bar -> None

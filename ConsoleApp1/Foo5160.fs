namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5160 =
    | Foo of Foo5159
    | Bar

[<RequireQualifiedAccess>]
module Foo5160 =
    let foo: Foo5160 = Foo5160.Foo Foo5159.foo

    let tryGetFoo (foo: Foo5160) : Foo5159 option =
        match foo with
        | Foo5160.Foo foo -> Some foo
        | Foo5160.Bar -> None

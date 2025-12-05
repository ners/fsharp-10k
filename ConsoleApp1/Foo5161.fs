namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5161 =
    | Foo of Foo5160
    | Bar

[<RequireQualifiedAccess>]
module Foo5161 =
    let foo: Foo5161 = Foo5161.Foo Foo5160.foo

    let tryGetFoo (foo: Foo5161) : Foo5160 option =
        match foo with
        | Foo5161.Foo foo -> Some foo
        | Foo5161.Bar -> None

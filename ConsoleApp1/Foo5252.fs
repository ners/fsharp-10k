namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5252 =
    | Foo of Foo5251
    | Bar

[<RequireQualifiedAccess>]
module Foo5252 =
    let foo: Foo5252 = Foo5252.Foo Foo5251.foo

    let tryGetFoo (foo: Foo5252) : Foo5251 option =
        match foo with
        | Foo5252.Foo foo -> Some foo
        | Foo5252.Bar -> None

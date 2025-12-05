namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5217 =
    | Foo of Foo5216
    | Bar

[<RequireQualifiedAccess>]
module Foo5217 =
    let foo: Foo5217 = Foo5217.Foo Foo5216.foo

    let tryGetFoo (foo: Foo5217) : Foo5216 option =
        match foo with
        | Foo5217.Foo foo -> Some foo
        | Foo5217.Bar -> None

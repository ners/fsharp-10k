namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5216 =
    | Foo of Foo5215
    | Bar

[<RequireQualifiedAccess>]
module Foo5216 =
    let foo: Foo5216 = Foo5216.Foo Foo5215.foo

    let tryGetFoo (foo: Foo5216) : Foo5215 option =
        match foo with
        | Foo5216.Foo foo -> Some foo
        | Foo5216.Bar -> None

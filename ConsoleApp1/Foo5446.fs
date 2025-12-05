namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5446 =
    | Foo of Foo5445
    | Bar

[<RequireQualifiedAccess>]
module Foo5446 =
    let foo: Foo5446 = Foo5446.Foo Foo5445.foo

    let tryGetFoo (foo: Foo5446) : Foo5445 option =
        match foo with
        | Foo5446.Foo foo -> Some foo
        | Foo5446.Bar -> None

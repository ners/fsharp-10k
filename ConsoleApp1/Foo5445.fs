namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5445 =
    | Foo of Foo5444
    | Bar

[<RequireQualifiedAccess>]
module Foo5445 =
    let foo: Foo5445 = Foo5445.Foo Foo5444.foo

    let tryGetFoo (foo: Foo5445) : Foo5444 option =
        match foo with
        | Foo5445.Foo foo -> Some foo
        | Foo5445.Bar -> None

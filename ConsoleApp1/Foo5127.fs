namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5127 =
    | Foo of Foo5126
    | Bar

[<RequireQualifiedAccess>]
module Foo5127 =
    let foo: Foo5127 = Foo5127.Foo Foo5126.foo

    let tryGetFoo (foo: Foo5127) : Foo5126 option =
        match foo with
        | Foo5127.Foo foo -> Some foo
        | Foo5127.Bar -> None

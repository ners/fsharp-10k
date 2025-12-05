namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5262 =
    | Foo of Foo5261
    | Bar

[<RequireQualifiedAccess>]
module Foo5262 =
    let foo: Foo5262 = Foo5262.Foo Foo5261.foo

    let tryGetFoo (foo: Foo5262) : Foo5261 option =
        match foo with
        | Foo5262.Foo foo -> Some foo
        | Foo5262.Bar -> None

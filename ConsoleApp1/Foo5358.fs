namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5358 =
    | Foo of Foo5357
    | Bar

[<RequireQualifiedAccess>]
module Foo5358 =
    let foo: Foo5358 = Foo5358.Foo Foo5357.foo

    let tryGetFoo (foo: Foo5358) : Foo5357 option =
        match foo with
        | Foo5358.Foo foo -> Some foo
        | Foo5358.Bar -> None

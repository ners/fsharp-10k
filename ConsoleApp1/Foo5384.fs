namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5384 =
    | Foo of Foo5383
    | Bar

[<RequireQualifiedAccess>]
module Foo5384 =
    let foo: Foo5384 = Foo5384.Foo Foo5383.foo

    let tryGetFoo (foo: Foo5384) : Foo5383 option =
        match foo with
        | Foo5384.Foo foo -> Some foo
        | Foo5384.Bar -> None

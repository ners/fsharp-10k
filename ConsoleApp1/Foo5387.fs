namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5387 =
    | Foo of Foo5386
    | Bar

[<RequireQualifiedAccess>]
module Foo5387 =
    let foo: Foo5387 = Foo5387.Foo Foo5386.foo

    let tryGetFoo (foo: Foo5387) : Foo5386 option =
        match foo with
        | Foo5387.Foo foo -> Some foo
        | Foo5387.Bar -> None

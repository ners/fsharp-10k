namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5439 =
    | Foo of Foo5438
    | Bar

[<RequireQualifiedAccess>]
module Foo5439 =
    let foo: Foo5439 = Foo5439.Foo Foo5438.foo

    let tryGetFoo (foo: Foo5439) : Foo5438 option =
        match foo with
        | Foo5439.Foo foo -> Some foo
        | Foo5439.Bar -> None

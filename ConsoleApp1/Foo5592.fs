namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5592 =
    | Foo of Foo5591
    | Bar

[<RequireQualifiedAccess>]
module Foo5592 =
    let foo: Foo5592 = Foo5592.Foo Foo5591.foo

    let tryGetFoo (foo: Foo5592) : Foo5591 option =
        match foo with
        | Foo5592.Foo foo -> Some foo
        | Foo5592.Bar -> None

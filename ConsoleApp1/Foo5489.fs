namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5489 =
    | Foo of Foo5488
    | Bar

[<RequireQualifiedAccess>]
module Foo5489 =
    let foo: Foo5489 = Foo5489.Foo Foo5488.foo

    let tryGetFoo (foo: Foo5489) : Foo5488 option =
        match foo with
        | Foo5489.Foo foo -> Some foo
        | Foo5489.Bar -> None

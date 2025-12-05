namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5654 =
    | Foo of Foo5653
    | Bar

[<RequireQualifiedAccess>]
module Foo5654 =
    let foo: Foo5654 = Foo5654.Foo Foo5653.foo

    let tryGetFoo (foo: Foo5654) : Foo5653 option =
        match foo with
        | Foo5654.Foo foo -> Some foo
        | Foo5654.Bar -> None

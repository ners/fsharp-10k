namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5684 =
    | Foo of Foo5683
    | Bar

[<RequireQualifiedAccess>]
module Foo5684 =
    let foo: Foo5684 = Foo5684.Foo Foo5683.foo

    let tryGetFoo (foo: Foo5684) : Foo5683 option =
        match foo with
        | Foo5684.Foo foo -> Some foo
        | Foo5684.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5685 =
    | Foo of Foo5684
    | Bar

[<RequireQualifiedAccess>]
module Foo5685 =
    let foo: Foo5685 = Foo5685.Foo Foo5684.foo

    let tryGetFoo (foo: Foo5685) : Foo5684 option =
        match foo with
        | Foo5685.Foo foo -> Some foo
        | Foo5685.Bar -> None

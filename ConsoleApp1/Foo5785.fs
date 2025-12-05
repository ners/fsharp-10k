namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5785 =
    | Foo of Foo5784
    | Bar

[<RequireQualifiedAccess>]
module Foo5785 =
    let foo: Foo5785 = Foo5785.Foo Foo5784.foo

    let tryGetFoo (foo: Foo5785) : Foo5784 option =
        match foo with
        | Foo5785.Foo foo -> Some foo
        | Foo5785.Bar -> None

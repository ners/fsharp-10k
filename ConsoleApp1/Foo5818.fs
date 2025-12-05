namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5818 =
    | Foo of Foo5817
    | Bar

[<RequireQualifiedAccess>]
module Foo5818 =
    let foo: Foo5818 = Foo5818.Foo Foo5817.foo

    let tryGetFoo (foo: Foo5818) : Foo5817 option =
        match foo with
        | Foo5818.Foo foo -> Some foo
        | Foo5818.Bar -> None

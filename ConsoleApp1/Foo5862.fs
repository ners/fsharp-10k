namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5862 =
    | Foo of Foo5861
    | Bar

[<RequireQualifiedAccess>]
module Foo5862 =
    let foo: Foo5862 = Foo5862.Foo Foo5861.foo

    let tryGetFoo (foo: Foo5862) : Foo5861 option =
        match foo with
        | Foo5862.Foo foo -> Some foo
        | Foo5862.Bar -> None

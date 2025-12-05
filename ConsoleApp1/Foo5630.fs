namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5630 =
    | Foo of Foo5629
    | Bar

[<RequireQualifiedAccess>]
module Foo5630 =
    let foo: Foo5630 = Foo5630.Foo Foo5629.foo

    let tryGetFoo (foo: Foo5630) : Foo5629 option =
        match foo with
        | Foo5630.Foo foo -> Some foo
        | Foo5630.Bar -> None

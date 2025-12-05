namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo630 =
    | Foo of Foo629
    | Bar

[<RequireQualifiedAccess>]
module Foo630 =
    let foo: Foo630 = Foo630.Foo Foo629.foo

    let tryGetFoo (foo: Foo630) : Foo629 option =
        match foo with
        | Foo630.Foo foo -> Some foo
        | Foo630.Bar -> None

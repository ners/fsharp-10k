namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo658 =
    | Foo of Foo657
    | Bar

[<RequireQualifiedAccess>]
module Foo658 =
    let foo: Foo658 = Foo658.Foo Foo657.foo

    let tryGetFoo (foo: Foo658) : Foo657 option =
        match foo with
        | Foo658.Foo foo -> Some foo
        | Foo658.Bar -> None

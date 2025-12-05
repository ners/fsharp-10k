namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo646 =
    | Foo of Foo645
    | Bar

[<RequireQualifiedAccess>]
module Foo646 =
    let foo: Foo646 = Foo646.Foo Foo645.foo

    let tryGetFoo (foo: Foo646) : Foo645 option =
        match foo with
        | Foo646.Foo foo -> Some foo
        | Foo646.Bar -> None

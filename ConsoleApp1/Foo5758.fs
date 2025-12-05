namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5758 =
    | Foo of Foo5757
    | Bar

[<RequireQualifiedAccess>]
module Foo5758 =
    let foo: Foo5758 = Foo5758.Foo Foo5757.foo

    let tryGetFoo (foo: Foo5758) : Foo5757 option =
        match foo with
        | Foo5758.Foo foo -> Some foo
        | Foo5758.Bar -> None

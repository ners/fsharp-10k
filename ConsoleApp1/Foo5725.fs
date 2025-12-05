namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5725 =
    | Foo of Foo5724
    | Bar

[<RequireQualifiedAccess>]
module Foo5725 =
    let foo: Foo5725 = Foo5725.Foo Foo5724.foo

    let tryGetFoo (foo: Foo5725) : Foo5724 option =
        match foo with
        | Foo5725.Foo foo -> Some foo
        | Foo5725.Bar -> None

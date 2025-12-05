namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5794 =
    | Foo of Foo5793
    | Bar

[<RequireQualifiedAccess>]
module Foo5794 =
    let foo: Foo5794 = Foo5794.Foo Foo5793.foo

    let tryGetFoo (foo: Foo5794) : Foo5793 option =
        match foo with
        | Foo5794.Foo foo -> Some foo
        | Foo5794.Bar -> None

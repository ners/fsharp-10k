namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5877 =
    | Foo of Foo5876
    | Bar

[<RequireQualifiedAccess>]
module Foo5877 =
    let foo: Foo5877 = Foo5877.Foo Foo5876.foo

    let tryGetFoo (foo: Foo5877) : Foo5876 option =
        match foo with
        | Foo5877.Foo foo -> Some foo
        | Foo5877.Bar -> None

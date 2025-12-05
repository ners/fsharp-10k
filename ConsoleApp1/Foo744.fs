namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo744 =
    | Foo of Foo743
    | Bar

[<RequireQualifiedAccess>]
module Foo744 =
    let foo: Foo744 = Foo744.Foo Foo743.foo

    let tryGetFoo (foo: Foo744) : Foo743 option =
        match foo with
        | Foo744.Foo foo -> Some foo
        | Foo744.Bar -> None

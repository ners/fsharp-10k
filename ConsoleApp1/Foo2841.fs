namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2841 =
    | Foo of Foo2840
    | Bar

[<RequireQualifiedAccess>]
module Foo2841 =
    let foo: Foo2841 = Foo2841.Foo Foo2840.foo

    let tryGetFoo (foo: Foo2841) : Foo2840 option =
        match foo with
        | Foo2841.Foo foo -> Some foo
        | Foo2841.Bar -> None

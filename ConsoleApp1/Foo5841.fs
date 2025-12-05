namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5841 =
    | Foo of Foo5840
    | Bar

[<RequireQualifiedAccess>]
module Foo5841 =
    let foo: Foo5841 = Foo5841.Foo Foo5840.foo

    let tryGetFoo (foo: Foo5841) : Foo5840 option =
        match foo with
        | Foo5841.Foo foo -> Some foo
        | Foo5841.Bar -> None

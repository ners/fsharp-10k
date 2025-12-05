namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5880 =
    | Foo of Foo5879
    | Bar

[<RequireQualifiedAccess>]
module Foo5880 =
    let foo: Foo5880 = Foo5880.Foo Foo5879.foo

    let tryGetFoo (foo: Foo5880) : Foo5879 option =
        match foo with
        | Foo5880.Foo foo -> Some foo
        | Foo5880.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5651 =
    | Foo of Foo5650
    | Bar

[<RequireQualifiedAccess>]
module Foo5651 =
    let foo: Foo5651 = Foo5651.Foo Foo5650.foo

    let tryGetFoo (foo: Foo5651) : Foo5650 option =
        match foo with
        | Foo5651.Foo foo -> Some foo
        | Foo5651.Bar -> None

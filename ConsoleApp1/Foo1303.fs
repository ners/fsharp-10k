namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1303 =
    | Foo of Foo1302
    | Bar

[<RequireQualifiedAccess>]
module Foo1303 =
    let foo: Foo1303 = Foo1303.Foo Foo1302.foo

    let tryGetFoo (foo: Foo1303) : Foo1302 option =
        match foo with
        | Foo1303.Foo foo -> Some foo
        | Foo1303.Bar -> None

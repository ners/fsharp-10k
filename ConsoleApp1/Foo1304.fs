namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1304 =
    | Foo of Foo1303
    | Bar

[<RequireQualifiedAccess>]
module Foo1304 =
    let foo: Foo1304 = Foo1304.Foo Foo1303.foo

    let tryGetFoo (foo: Foo1304) : Foo1303 option =
        match foo with
        | Foo1304.Foo foo -> Some foo
        | Foo1304.Bar -> None

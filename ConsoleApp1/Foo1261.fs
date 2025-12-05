namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1261 =
    | Foo of Foo1260
    | Bar

[<RequireQualifiedAccess>]
module Foo1261 =
    let foo: Foo1261 = Foo1261.Foo Foo1260.foo

    let tryGetFoo (foo: Foo1261) : Foo1260 option =
        match foo with
        | Foo1261.Foo foo -> Some foo
        | Foo1261.Bar -> None

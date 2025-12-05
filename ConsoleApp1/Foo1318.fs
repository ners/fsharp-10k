namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1318 =
    | Foo of Foo1317
    | Bar

[<RequireQualifiedAccess>]
module Foo1318 =
    let foo: Foo1318 = Foo1318.Foo Foo1317.foo

    let tryGetFoo (foo: Foo1318) : Foo1317 option =
        match foo with
        | Foo1318.Foo foo -> Some foo
        | Foo1318.Bar -> None

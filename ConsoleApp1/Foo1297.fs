namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1297 =
    | Foo of Foo1296
    | Bar

[<RequireQualifiedAccess>]
module Foo1297 =
    let foo: Foo1297 = Foo1297.Foo Foo1296.foo

    let tryGetFoo (foo: Foo1297) : Foo1296 option =
        match foo with
        | Foo1297.Foo foo -> Some foo
        | Foo1297.Bar -> None

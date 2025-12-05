namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1248 =
    | Foo of Foo1247
    | Bar

[<RequireQualifiedAccess>]
module Foo1248 =
    let foo: Foo1248 = Foo1248.Foo Foo1247.foo

    let tryGetFoo (foo: Foo1248) : Foo1247 option =
        match foo with
        | Foo1248.Foo foo -> Some foo
        | Foo1248.Bar -> None

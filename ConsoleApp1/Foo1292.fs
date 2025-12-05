namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1292 =
    | Foo of Foo1291
    | Bar

[<RequireQualifiedAccess>]
module Foo1292 =
    let foo: Foo1292 = Foo1292.Foo Foo1291.foo

    let tryGetFoo (foo: Foo1292) : Foo1291 option =
        match foo with
        | Foo1292.Foo foo -> Some foo
        | Foo1292.Bar -> None

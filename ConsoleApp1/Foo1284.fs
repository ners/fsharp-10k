namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1284 =
    | Foo of Foo1283
    | Bar

[<RequireQualifiedAccess>]
module Foo1284 =
    let foo: Foo1284 = Foo1284.Foo Foo1283.foo

    let tryGetFoo (foo: Foo1284) : Foo1283 option =
        match foo with
        | Foo1284.Foo foo -> Some foo
        | Foo1284.Bar -> None

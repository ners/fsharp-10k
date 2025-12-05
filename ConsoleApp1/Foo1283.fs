namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1283 =
    | Foo of Foo1282
    | Bar

[<RequireQualifiedAccess>]
module Foo1283 =
    let foo: Foo1283 = Foo1283.Foo Foo1282.foo

    let tryGetFoo (foo: Foo1283) : Foo1282 option =
        match foo with
        | Foo1283.Foo foo -> Some foo
        | Foo1283.Bar -> None

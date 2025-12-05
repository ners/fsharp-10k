namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1419 =
    | Foo of Foo1418
    | Bar

[<RequireQualifiedAccess>]
module Foo1419 =
    let foo: Foo1419 = Foo1419.Foo Foo1418.foo

    let tryGetFoo (foo: Foo1419) : Foo1418 option =
        match foo with
        | Foo1419.Foo foo -> Some foo
        | Foo1419.Bar -> None

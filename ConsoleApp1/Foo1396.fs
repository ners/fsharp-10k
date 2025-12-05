namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1396 =
    | Foo of Foo1395
    | Bar

[<RequireQualifiedAccess>]
module Foo1396 =
    let foo: Foo1396 = Foo1396.Foo Foo1395.foo

    let tryGetFoo (foo: Foo1396) : Foo1395 option =
        match foo with
        | Foo1396.Foo foo -> Some foo
        | Foo1396.Bar -> None

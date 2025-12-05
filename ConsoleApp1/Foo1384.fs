namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1384 =
    | Foo of Foo1383
    | Bar

[<RequireQualifiedAccess>]
module Foo1384 =
    let foo: Foo1384 = Foo1384.Foo Foo1383.foo

    let tryGetFoo (foo: Foo1384) : Foo1383 option =
        match foo with
        | Foo1384.Foo foo -> Some foo
        | Foo1384.Bar -> None

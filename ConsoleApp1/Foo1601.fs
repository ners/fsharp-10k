namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1601 =
    | Foo of Foo1600
    | Bar

[<RequireQualifiedAccess>]
module Foo1601 =
    let foo: Foo1601 = Foo1601.Foo Foo1600.foo

    let tryGetFoo (foo: Foo1601) : Foo1600 option =
        match foo with
        | Foo1601.Foo foo -> Some foo
        | Foo1601.Bar -> None

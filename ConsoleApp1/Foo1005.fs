namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1005 =
    | Foo of Foo1004
    | Bar

[<RequireQualifiedAccess>]
module Foo1005 =
    let foo: Foo1005 = Foo1005.Foo Foo1004.foo

    let tryGetFoo (foo: Foo1005) : Foo1004 option =
        match foo with
        | Foo1005.Foo foo -> Some foo
        | Foo1005.Bar -> None

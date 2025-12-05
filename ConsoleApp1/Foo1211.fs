namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1211 =
    | Foo of Foo1210
    | Bar

[<RequireQualifiedAccess>]
module Foo1211 =
    let foo: Foo1211 = Foo1211.Foo Foo1210.foo

    let tryGetFoo (foo: Foo1211) : Foo1210 option =
        match foo with
        | Foo1211.Foo foo -> Some foo
        | Foo1211.Bar -> None

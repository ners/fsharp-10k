namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1262 =
    | Foo of Foo1261
    | Bar

[<RequireQualifiedAccess>]
module Foo1262 =
    let foo: Foo1262 = Foo1262.Foo Foo1261.foo

    let tryGetFoo (foo: Foo1262) : Foo1261 option =
        match foo with
        | Foo1262.Foo foo -> Some foo
        | Foo1262.Bar -> None

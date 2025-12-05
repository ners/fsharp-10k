namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1146 =
    | Foo of Foo1145
    | Bar

[<RequireQualifiedAccess>]
module Foo1146 =
    let foo: Foo1146 = Foo1146.Foo Foo1145.foo

    let tryGetFoo (foo: Foo1146) : Foo1145 option =
        match foo with
        | Foo1146.Foo foo -> Some foo
        | Foo1146.Bar -> None

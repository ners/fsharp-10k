namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1210 =
    | Foo of Foo1209
    | Bar

[<RequireQualifiedAccess>]
module Foo1210 =
    let foo: Foo1210 = Foo1210.Foo Foo1209.foo

    let tryGetFoo (foo: Foo1210) : Foo1209 option =
        match foo with
        | Foo1210.Foo foo -> Some foo
        | Foo1210.Bar -> None

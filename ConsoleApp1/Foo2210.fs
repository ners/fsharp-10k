namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2210 =
    | Foo of Foo2209
    | Bar

[<RequireQualifiedAccess>]
module Foo2210 =
    let foo: Foo2210 = Foo2210.Foo Foo2209.foo

    let tryGetFoo (foo: Foo2210) : Foo2209 option =
        match foo with
        | Foo2210.Foo foo -> Some foo
        | Foo2210.Bar -> None

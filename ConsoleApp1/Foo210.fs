namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo210 =
    | Foo of Foo209
    | Bar

[<RequireQualifiedAccess>]
module Foo210 =
    let foo: Foo210 = Foo210.Foo Foo209.foo

    let tryGetFoo (foo: Foo210) : Foo209 option =
        match foo with
        | Foo210.Foo foo -> Some foo
        | Foo210.Bar -> None

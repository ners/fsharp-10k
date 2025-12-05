namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3262 =
    | Foo of Foo3261
    | Bar

[<RequireQualifiedAccess>]
module Foo3262 =
    let foo: Foo3262 = Foo3262.Foo Foo3261.foo

    let tryGetFoo (foo: Foo3262) : Foo3261 option =
        match foo with
        | Foo3262.Foo foo -> Some foo
        | Foo3262.Bar -> None

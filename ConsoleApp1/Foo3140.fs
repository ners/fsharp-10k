namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3140 =
    | Foo of Foo3139
    | Bar

[<RequireQualifiedAccess>]
module Foo3140 =
    let foo: Foo3140 = Foo3140.Foo Foo3139.foo

    let tryGetFoo (foo: Foo3140) : Foo3139 option =
        match foo with
        | Foo3140.Foo foo -> Some foo
        | Foo3140.Bar -> None

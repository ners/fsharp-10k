namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3139 =
    | Foo of Foo3138
    | Bar

[<RequireQualifiedAccess>]
module Foo3139 =
    let foo: Foo3139 = Foo3139.Foo Foo3138.foo

    let tryGetFoo (foo: Foo3139) : Foo3138 option =
        match foo with
        | Foo3139.Foo foo -> Some foo
        | Foo3139.Bar -> None

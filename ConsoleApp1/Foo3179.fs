namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3179 =
    | Foo of Foo3178
    | Bar

[<RequireQualifiedAccess>]
module Foo3179 =
    let foo: Foo3179 = Foo3179.Foo Foo3178.foo

    let tryGetFoo (foo: Foo3179) : Foo3178 option =
        match foo with
        | Foo3179.Foo foo -> Some foo
        | Foo3179.Bar -> None

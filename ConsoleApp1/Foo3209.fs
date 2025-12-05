namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3209 =
    | Foo of Foo3208
    | Bar

[<RequireQualifiedAccess>]
module Foo3209 =
    let foo: Foo3209 = Foo3209.Foo Foo3208.foo

    let tryGetFoo (foo: Foo3209) : Foo3208 option =
        match foo with
        | Foo3209.Foo foo -> Some foo
        | Foo3209.Bar -> None

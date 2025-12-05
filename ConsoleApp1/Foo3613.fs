namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3613 =
    | Foo of Foo3612
    | Bar

[<RequireQualifiedAccess>]
module Foo3613 =
    let foo: Foo3613 = Foo3613.Foo Foo3612.foo

    let tryGetFoo (foo: Foo3613) : Foo3612 option =
        match foo with
        | Foo3613.Foo foo -> Some foo
        | Foo3613.Bar -> None

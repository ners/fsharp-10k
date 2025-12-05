namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3236 =
    | Foo of Foo3235
    | Bar

[<RequireQualifiedAccess>]
module Foo3236 =
    let foo: Foo3236 = Foo3236.Foo Foo3235.foo

    let tryGetFoo (foo: Foo3236) : Foo3235 option =
        match foo with
        | Foo3236.Foo foo -> Some foo
        | Foo3236.Bar -> None

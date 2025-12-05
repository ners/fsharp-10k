namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3302 =
    | Foo of Foo3301
    | Bar

[<RequireQualifiedAccess>]
module Foo3302 =
    let foo: Foo3302 = Foo3302.Foo Foo3301.foo

    let tryGetFoo (foo: Foo3302) : Foo3301 option =
        match foo with
        | Foo3302.Foo foo -> Some foo
        | Foo3302.Bar -> None

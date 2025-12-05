namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3305 =
    | Foo of Foo3304
    | Bar

[<RequireQualifiedAccess>]
module Foo3305 =
    let foo: Foo3305 = Foo3305.Foo Foo3304.foo

    let tryGetFoo (foo: Foo3305) : Foo3304 option =
        match foo with
        | Foo3305.Foo foo -> Some foo
        | Foo3305.Bar -> None

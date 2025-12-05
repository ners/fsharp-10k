namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3248 =
    | Foo of Foo3247
    | Bar

[<RequireQualifiedAccess>]
module Foo3248 =
    let foo: Foo3248 = Foo3248.Foo Foo3247.foo

    let tryGetFoo (foo: Foo3248) : Foo3247 option =
        match foo with
        | Foo3248.Foo foo -> Some foo
        | Foo3248.Bar -> None

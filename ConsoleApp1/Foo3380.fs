namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3380 =
    | Foo of Foo3379
    | Bar

[<RequireQualifiedAccess>]
module Foo3380 =
    let foo: Foo3380 = Foo3380.Foo Foo3379.foo

    let tryGetFoo (foo: Foo3380) : Foo3379 option =
        match foo with
        | Foo3380.Foo foo -> Some foo
        | Foo3380.Bar -> None

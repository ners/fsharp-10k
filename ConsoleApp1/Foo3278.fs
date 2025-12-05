namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3278 =
    | Foo of Foo3277
    | Bar

[<RequireQualifiedAccess>]
module Foo3278 =
    let foo: Foo3278 = Foo3278.Foo Foo3277.foo

    let tryGetFoo (foo: Foo3278) : Foo3277 option =
        match foo with
        | Foo3278.Foo foo -> Some foo
        | Foo3278.Bar -> None

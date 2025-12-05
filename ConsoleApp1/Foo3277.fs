namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3277 =
    | Foo of Foo3276
    | Bar

[<RequireQualifiedAccess>]
module Foo3277 =
    let foo: Foo3277 = Foo3277.Foo Foo3276.foo

    let tryGetFoo (foo: Foo3277) : Foo3276 option =
        match foo with
        | Foo3277.Foo foo -> Some foo
        | Foo3277.Bar -> None

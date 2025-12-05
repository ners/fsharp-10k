namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3312 =
    | Foo of Foo3311
    | Bar

[<RequireQualifiedAccess>]
module Foo3312 =
    let foo: Foo3312 = Foo3312.Foo Foo3311.foo

    let tryGetFoo (foo: Foo3312) : Foo3311 option =
        match foo with
        | Foo3312.Foo foo -> Some foo
        | Foo3312.Bar -> None

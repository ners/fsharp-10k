namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3313 =
    | Foo of Foo3312
    | Bar

[<RequireQualifiedAccess>]
module Foo3313 =
    let foo: Foo3313 = Foo3313.Foo Foo3312.foo

    let tryGetFoo (foo: Foo3313) : Foo3312 option =
        match foo with
        | Foo3313.Foo foo -> Some foo
        | Foo3313.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3327 =
    | Foo of Foo3326
    | Bar

[<RequireQualifiedAccess>]
module Foo3327 =
    let foo: Foo3327 = Foo3327.Foo Foo3326.foo

    let tryGetFoo (foo: Foo3327) : Foo3326 option =
        match foo with
        | Foo3327.Foo foo -> Some foo
        | Foo3327.Bar -> None

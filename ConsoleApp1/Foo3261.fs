namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3261 =
    | Foo of Foo3260
    | Bar

[<RequireQualifiedAccess>]
module Foo3261 =
    let foo: Foo3261 = Foo3261.Foo Foo3260.foo

    let tryGetFoo (foo: Foo3261) : Foo3260 option =
        match foo with
        | Foo3261.Foo foo -> Some foo
        | Foo3261.Bar -> None

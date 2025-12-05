namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3701 =
    | Foo of Foo3700
    | Bar

[<RequireQualifiedAccess>]
module Foo3701 =
    let foo: Foo3701 = Foo3701.Foo Foo3700.foo

    let tryGetFoo (foo: Foo3701) : Foo3700 option =
        match foo with
        | Foo3701.Foo foo -> Some foo
        | Foo3701.Bar -> None

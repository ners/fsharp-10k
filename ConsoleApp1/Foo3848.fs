namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3848 =
    | Foo of Foo3847
    | Bar

[<RequireQualifiedAccess>]
module Foo3848 =
    let foo: Foo3848 = Foo3848.Foo Foo3847.foo

    let tryGetFoo (foo: Foo3848) : Foo3847 option =
        match foo with
        | Foo3848.Foo foo -> Some foo
        | Foo3848.Bar -> None

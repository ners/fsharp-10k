namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3674 =
    | Foo of Foo3673
    | Bar

[<RequireQualifiedAccess>]
module Foo3674 =
    let foo: Foo3674 = Foo3674.Foo Foo3673.foo

    let tryGetFoo (foo: Foo3674) : Foo3673 option =
        match foo with
        | Foo3674.Foo foo -> Some foo
        | Foo3674.Bar -> None

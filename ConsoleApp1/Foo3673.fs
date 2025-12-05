namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3673 =
    | Foo of Foo3672
    | Bar

[<RequireQualifiedAccess>]
module Foo3673 =
    let foo: Foo3673 = Foo3673.Foo Foo3672.foo

    let tryGetFoo (foo: Foo3673) : Foo3672 option =
        match foo with
        | Foo3673.Foo foo -> Some foo
        | Foo3673.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3710 =
    | Foo of Foo3709
    | Bar

[<RequireQualifiedAccess>]
module Foo3710 =
    let foo: Foo3710 = Foo3710.Foo Foo3709.foo

    let tryGetFoo (foo: Foo3710) : Foo3709 option =
        match foo with
        | Foo3710.Foo foo -> Some foo
        | Foo3710.Bar -> None

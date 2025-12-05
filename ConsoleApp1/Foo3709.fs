namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3709 =
    | Foo of Foo3708
    | Bar

[<RequireQualifiedAccess>]
module Foo3709 =
    let foo: Foo3709 = Foo3709.Foo Foo3708.foo

    let tryGetFoo (foo: Foo3709) : Foo3708 option =
        match foo with
        | Foo3709.Foo foo -> Some foo
        | Foo3709.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3548 =
    | Foo of Foo3547
    | Bar

[<RequireQualifiedAccess>]
module Foo3548 =
    let foo: Foo3548 = Foo3548.Foo Foo3547.foo

    let tryGetFoo (foo: Foo3548) : Foo3547 option =
        match foo with
        | Foo3548.Foo foo -> Some foo
        | Foo3548.Bar -> None

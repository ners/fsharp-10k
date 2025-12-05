namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3643 =
    | Foo of Foo3642
    | Bar

[<RequireQualifiedAccess>]
module Foo3643 =
    let foo: Foo3643 = Foo3643.Foo Foo3642.foo

    let tryGetFoo (foo: Foo3643) : Foo3642 option =
        match foo with
        | Foo3643.Foo foo -> Some foo
        | Foo3643.Bar -> None

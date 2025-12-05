namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3778 =
    | Foo of Foo3777
    | Bar

[<RequireQualifiedAccess>]
module Foo3778 =
    let foo: Foo3778 = Foo3778.Foo Foo3777.foo

    let tryGetFoo (foo: Foo3778) : Foo3777 option =
        match foo with
        | Foo3778.Foo foo -> Some foo
        | Foo3778.Bar -> None

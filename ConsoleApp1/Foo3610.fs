namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3610 =
    | Foo of Foo3609
    | Bar

[<RequireQualifiedAccess>]
module Foo3610 =
    let foo: Foo3610 = Foo3610.Foo Foo3609.foo

    let tryGetFoo (foo: Foo3610) : Foo3609 option =
        match foo with
        | Foo3610.Foo foo -> Some foo
        | Foo3610.Bar -> None

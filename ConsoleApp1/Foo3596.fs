namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3596 =
    | Foo of Foo3595
    | Bar

[<RequireQualifiedAccess>]
module Foo3596 =
    let foo: Foo3596 = Foo3596.Foo Foo3595.foo

    let tryGetFoo (foo: Foo3596) : Foo3595 option =
        match foo with
        | Foo3596.Foo foo -> Some foo
        | Foo3596.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3632 =
    | Foo of Foo3631
    | Bar

[<RequireQualifiedAccess>]
module Foo3632 =
    let foo: Foo3632 = Foo3632.Foo Foo3631.foo

    let tryGetFoo (foo: Foo3632) : Foo3631 option =
        match foo with
        | Foo3632.Foo foo -> Some foo
        | Foo3632.Bar -> None

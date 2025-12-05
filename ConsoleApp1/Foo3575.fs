namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3575 =
    | Foo of Foo3574
    | Bar

[<RequireQualifiedAccess>]
module Foo3575 =
    let foo: Foo3575 = Foo3575.Foo Foo3574.foo

    let tryGetFoo (foo: Foo3575) : Foo3574 option =
        match foo with
        | Foo3575.Foo foo -> Some foo
        | Foo3575.Bar -> None

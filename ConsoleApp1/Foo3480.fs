namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3480 =
    | Foo of Foo3479
    | Bar

[<RequireQualifiedAccess>]
module Foo3480 =
    let foo: Foo3480 = Foo3480.Foo Foo3479.foo

    let tryGetFoo (foo: Foo3480) : Foo3479 option =
        match foo with
        | Foo3480.Foo foo -> Some foo
        | Foo3480.Bar -> None

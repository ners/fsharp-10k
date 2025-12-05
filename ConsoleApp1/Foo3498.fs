namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3498 =
    | Foo of Foo3497
    | Bar

[<RequireQualifiedAccess>]
module Foo3498 =
    let foo: Foo3498 = Foo3498.Foo Foo3497.foo

    let tryGetFoo (foo: Foo3498) : Foo3497 option =
        match foo with
        | Foo3498.Foo foo -> Some foo
        | Foo3498.Bar -> None

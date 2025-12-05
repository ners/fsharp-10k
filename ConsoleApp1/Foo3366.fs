namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3366 =
    | Foo of Foo3365
    | Bar

[<RequireQualifiedAccess>]
module Foo3366 =
    let foo: Foo3366 = Foo3366.Foo Foo3365.foo

    let tryGetFoo (foo: Foo3366) : Foo3365 option =
        match foo with
        | Foo3366.Foo foo -> Some foo
        | Foo3366.Bar -> None

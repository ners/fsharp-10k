namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3475 =
    | Foo of Foo3474
    | Bar

[<RequireQualifiedAccess>]
module Foo3475 =
    let foo: Foo3475 = Foo3475.Foo Foo3474.foo

    let tryGetFoo (foo: Foo3475) : Foo3474 option =
        match foo with
        | Foo3475.Foo foo -> Some foo
        | Foo3475.Bar -> None

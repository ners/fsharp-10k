namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3432 =
    | Foo of Foo3431
    | Bar

[<RequireQualifiedAccess>]
module Foo3432 =
    let foo: Foo3432 = Foo3432.Foo Foo3431.foo

    let tryGetFoo (foo: Foo3432) : Foo3431 option =
        match foo with
        | Foo3432.Foo foo -> Some foo
        | Foo3432.Bar -> None

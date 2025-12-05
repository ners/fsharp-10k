namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3573 =
    | Foo of Foo3572
    | Bar

[<RequireQualifiedAccess>]
module Foo3573 =
    let foo: Foo3573 = Foo3573.Foo Foo3572.foo

    let tryGetFoo (foo: Foo3573) : Foo3572 option =
        match foo with
        | Foo3573.Foo foo -> Some foo
        | Foo3573.Bar -> None

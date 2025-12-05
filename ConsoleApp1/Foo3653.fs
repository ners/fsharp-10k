namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3653 =
    | Foo of Foo3652
    | Bar

[<RequireQualifiedAccess>]
module Foo3653 =
    let foo: Foo3653 = Foo3653.Foo Foo3652.foo

    let tryGetFoo (foo: Foo3653) : Foo3652 option =
        match foo with
        | Foo3653.Foo foo -> Some foo
        | Foo3653.Bar -> None

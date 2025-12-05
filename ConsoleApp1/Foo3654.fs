namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3654 =
    | Foo of Foo3653
    | Bar

[<RequireQualifiedAccess>]
module Foo3654 =
    let foo: Foo3654 = Foo3654.Foo Foo3653.foo

    let tryGetFoo (foo: Foo3654) : Foo3653 option =
        match foo with
        | Foo3654.Foo foo -> Some foo
        | Foo3654.Bar -> None

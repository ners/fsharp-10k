namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3529 =
    | Foo of Foo3528
    | Bar

[<RequireQualifiedAccess>]
module Foo3529 =
    let foo: Foo3529 = Foo3529.Foo Foo3528.foo

    let tryGetFoo (foo: Foo3529) : Foo3528 option =
        match foo with
        | Foo3529.Foo foo -> Some foo
        | Foo3529.Bar -> None

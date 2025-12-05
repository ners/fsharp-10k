namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3629 =
    | Foo of Foo3628
    | Bar

[<RequireQualifiedAccess>]
module Foo3629 =
    let foo: Foo3629 = Foo3629.Foo Foo3628.foo

    let tryGetFoo (foo: Foo3629) : Foo3628 option =
        match foo with
        | Foo3629.Foo foo -> Some foo
        | Foo3629.Bar -> None

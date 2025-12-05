namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3947 =
    | Foo of Foo3946
    | Bar

[<RequireQualifiedAccess>]
module Foo3947 =
    let foo: Foo3947 = Foo3947.Foo Foo3946.foo

    let tryGetFoo (foo: Foo3947) : Foo3946 option =
        match foo with
        | Foo3947.Foo foo -> Some foo
        | Foo3947.Bar -> None

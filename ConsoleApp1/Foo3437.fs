namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3437 =
    | Foo of Foo3436
    | Bar

[<RequireQualifiedAccess>]
module Foo3437 =
    let foo: Foo3437 = Foo3437.Foo Foo3436.foo

    let tryGetFoo (foo: Foo3437) : Foo3436 option =
        match foo with
        | Foo3437.Foo foo -> Some foo
        | Foo3437.Bar -> None

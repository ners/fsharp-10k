namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3737 =
    | Foo of Foo3736
    | Bar

[<RequireQualifiedAccess>]
module Foo3737 =
    let foo: Foo3737 = Foo3737.Foo Foo3736.foo

    let tryGetFoo (foo: Foo3737) : Foo3736 option =
        match foo with
        | Foo3737.Foo foo -> Some foo
        | Foo3737.Bar -> None

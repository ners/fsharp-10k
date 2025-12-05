namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3736 =
    | Foo of Foo3735
    | Bar

[<RequireQualifiedAccess>]
module Foo3736 =
    let foo: Foo3736 = Foo3736.Foo Foo3735.foo

    let tryGetFoo (foo: Foo3736) : Foo3735 option =
        match foo with
        | Foo3736.Foo foo -> Some foo
        | Foo3736.Bar -> None

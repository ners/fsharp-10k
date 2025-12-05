namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3376 =
    | Foo of Foo3375
    | Bar

[<RequireQualifiedAccess>]
module Foo3376 =
    let foo: Foo3376 = Foo3376.Foo Foo3375.foo

    let tryGetFoo (foo: Foo3376) : Foo3375 option =
        match foo with
        | Foo3376.Foo foo -> Some foo
        | Foo3376.Bar -> None

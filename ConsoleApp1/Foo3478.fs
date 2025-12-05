namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3478 =
    | Foo of Foo3477
    | Bar

[<RequireQualifiedAccess>]
module Foo3478 =
    let foo: Foo3478 = Foo3478.Foo Foo3477.foo

    let tryGetFoo (foo: Foo3478) : Foo3477 option =
        match foo with
        | Foo3478.Foo foo -> Some foo
        | Foo3478.Bar -> None

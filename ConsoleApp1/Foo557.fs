namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo557 =
    | Foo of Foo556
    | Bar

[<RequireQualifiedAccess>]
module Foo557 =
    let foo: Foo557 = Foo557.Foo Foo556.foo

    let tryGetFoo (foo: Foo557) : Foo556 option =
        match foo with
        | Foo557.Foo foo -> Some foo
        | Foo557.Bar -> None

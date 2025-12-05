namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3592 =
    | Foo of Foo3591
    | Bar

[<RequireQualifiedAccess>]
module Foo3592 =
    let foo: Foo3592 = Foo3592.Foo Foo3591.foo

    let tryGetFoo (foo: Foo3592) : Foo3591 option =
        match foo with
        | Foo3592.Foo foo -> Some foo
        | Foo3592.Bar -> None

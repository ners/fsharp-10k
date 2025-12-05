namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo550 =
    | Foo of Foo549
    | Bar

[<RequireQualifiedAccess>]
module Foo550 =
    let foo: Foo550 = Foo550.Foo Foo549.foo

    let tryGetFoo (foo: Foo550) : Foo549 option =
        match foo with
        | Foo550.Foo foo -> Some foo
        | Foo550.Bar -> None

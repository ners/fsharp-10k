namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3593 =
    | Foo of Foo3592
    | Bar

[<RequireQualifiedAccess>]
module Foo3593 =
    let foo: Foo3593 = Foo3593.Foo Foo3592.foo

    let tryGetFoo (foo: Foo3593) : Foo3592 option =
        match foo with
        | Foo3593.Foo foo -> Some foo
        | Foo3593.Bar -> None

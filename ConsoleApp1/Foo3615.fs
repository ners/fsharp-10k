namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3615 =
    | Foo of Foo3614
    | Bar

[<RequireQualifiedAccess>]
module Foo3615 =
    let foo: Foo3615 = Foo3615.Foo Foo3614.foo

    let tryGetFoo (foo: Foo3615) : Foo3614 option =
        match foo with
        | Foo3615.Foo foo -> Some foo
        | Foo3615.Bar -> None

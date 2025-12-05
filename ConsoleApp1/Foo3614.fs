namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3614 =
    | Foo of Foo3613
    | Bar

[<RequireQualifiedAccess>]
module Foo3614 =
    let foo: Foo3614 = Foo3614.Foo Foo3613.foo

    let tryGetFoo (foo: Foo3614) : Foo3613 option =
        match foo with
        | Foo3614.Foo foo -> Some foo
        | Foo3614.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3546 =
    | Foo of Foo3545
    | Bar

[<RequireQualifiedAccess>]
module Foo3546 =
    let foo: Foo3546 = Foo3546.Foo Foo3545.foo

    let tryGetFoo (foo: Foo3546) : Foo3545 option =
        match foo with
        | Foo3546.Foo foo -> Some foo
        | Foo3546.Bar -> None

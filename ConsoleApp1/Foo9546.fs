namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9546 =
    | Foo of Foo9545
    | Bar

[<RequireQualifiedAccess>]
module Foo9546 =
    let foo: Foo9546 = Foo9546.Foo Foo9545.foo

    let tryGetFoo (foo: Foo9546) : Foo9545 option =
        match foo with
        | Foo9546.Foo foo -> Some foo
        | Foo9546.Bar -> None

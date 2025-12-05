namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9860 =
    | Foo of Foo9859
    | Bar

[<RequireQualifiedAccess>]
module Foo9860 =
    let foo: Foo9860 = Foo9860.Foo Foo9859.foo

    let tryGetFoo (foo: Foo9860) : Foo9859 option =
        match foo with
        | Foo9860.Foo foo -> Some foo
        | Foo9860.Bar -> None

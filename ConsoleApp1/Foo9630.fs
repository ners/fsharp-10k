namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9630 =
    | Foo of Foo9629
    | Bar

[<RequireQualifiedAccess>]
module Foo9630 =
    let foo: Foo9630 = Foo9630.Foo Foo9629.foo

    let tryGetFoo (foo: Foo9630) : Foo9629 option =
        match foo with
        | Foo9630.Foo foo -> Some foo
        | Foo9630.Bar -> None

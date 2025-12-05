namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9549 =
    | Foo of Foo9548
    | Bar

[<RequireQualifiedAccess>]
module Foo9549 =
    let foo: Foo9549 = Foo9549.Foo Foo9548.foo

    let tryGetFoo (foo: Foo9549) : Foo9548 option =
        match foo with
        | Foo9549.Foo foo -> Some foo
        | Foo9549.Bar -> None

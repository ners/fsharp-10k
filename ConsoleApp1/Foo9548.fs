namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9548 =
    | Foo of Foo9547
    | Bar

[<RequireQualifiedAccess>]
module Foo9548 =
    let foo: Foo9548 = Foo9548.Foo Foo9547.foo

    let tryGetFoo (foo: Foo9548) : Foo9547 option =
        match foo with
        | Foo9548.Foo foo -> Some foo
        | Foo9548.Bar -> None

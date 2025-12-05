namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9568 =
    | Foo of Foo9567
    | Bar

[<RequireQualifiedAccess>]
module Foo9568 =
    let foo: Foo9568 = Foo9568.Foo Foo9567.foo

    let tryGetFoo (foo: Foo9568) : Foo9567 option =
        match foo with
        | Foo9568.Foo foo -> Some foo
        | Foo9568.Bar -> None

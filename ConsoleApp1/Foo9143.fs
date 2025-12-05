namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9143 =
    | Foo of Foo9142
    | Bar

[<RequireQualifiedAccess>]
module Foo9143 =
    let foo: Foo9143 = Foo9143.Foo Foo9142.foo

    let tryGetFoo (foo: Foo9143) : Foo9142 option =
        match foo with
        | Foo9143.Foo foo -> Some foo
        | Foo9143.Bar -> None

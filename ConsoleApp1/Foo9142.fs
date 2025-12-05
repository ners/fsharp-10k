namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9142 =
    | Foo of Foo9141
    | Bar

[<RequireQualifiedAccess>]
module Foo9142 =
    let foo: Foo9142 = Foo9142.Foo Foo9141.foo

    let tryGetFoo (foo: Foo9142) : Foo9141 option =
        match foo with
        | Foo9142.Foo foo -> Some foo
        | Foo9142.Bar -> None

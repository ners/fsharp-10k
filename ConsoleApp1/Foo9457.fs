namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9457 =
    | Foo of Foo9456
    | Bar

[<RequireQualifiedAccess>]
module Foo9457 =
    let foo: Foo9457 = Foo9457.Foo Foo9456.foo

    let tryGetFoo (foo: Foo9457) : Foo9456 option =
        match foo with
        | Foo9457.Foo foo -> Some foo
        | Foo9457.Bar -> None

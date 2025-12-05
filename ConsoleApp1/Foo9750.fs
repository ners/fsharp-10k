namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9750 =
    | Foo of Foo9749
    | Bar

[<RequireQualifiedAccess>]
module Foo9750 =
    let foo: Foo9750 = Foo9750.Foo Foo9749.foo

    let tryGetFoo (foo: Foo9750) : Foo9749 option =
        match foo with
        | Foo9750.Foo foo -> Some foo
        | Foo9750.Bar -> None

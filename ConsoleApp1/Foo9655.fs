namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9655 =
    | Foo of Foo9654
    | Bar

[<RequireQualifiedAccess>]
module Foo9655 =
    let foo: Foo9655 = Foo9655.Foo Foo9654.foo

    let tryGetFoo (foo: Foo9655) : Foo9654 option =
        match foo with
        | Foo9655.Foo foo -> Some foo
        | Foo9655.Bar -> None

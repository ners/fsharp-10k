namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9651 =
    | Foo of Foo9650
    | Bar

[<RequireQualifiedAccess>]
module Foo9651 =
    let foo: Foo9651 = Foo9651.Foo Foo9650.foo

    let tryGetFoo (foo: Foo9651) : Foo9650 option =
        match foo with
        | Foo9651.Foo foo -> Some foo
        | Foo9651.Bar -> None

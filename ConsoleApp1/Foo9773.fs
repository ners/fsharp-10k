namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9773 =
    | Foo of Foo9772
    | Bar

[<RequireQualifiedAccess>]
module Foo9773 =
    let foo: Foo9773 = Foo9773.Foo Foo9772.foo

    let tryGetFoo (foo: Foo9773) : Foo9772 option =
        match foo with
        | Foo9773.Foo foo -> Some foo
        | Foo9773.Bar -> None

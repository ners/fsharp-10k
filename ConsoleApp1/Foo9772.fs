namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9772 =
    | Foo of Foo9771
    | Bar

[<RequireQualifiedAccess>]
module Foo9772 =
    let foo: Foo9772 = Foo9772.Foo Foo9771.foo

    let tryGetFoo (foo: Foo9772) : Foo9771 option =
        match foo with
        | Foo9772.Foo foo -> Some foo
        | Foo9772.Bar -> None

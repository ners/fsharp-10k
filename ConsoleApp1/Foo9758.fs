namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9758 =
    | Foo of Foo9757
    | Bar

[<RequireQualifiedAccess>]
module Foo9758 =
    let foo: Foo9758 = Foo9758.Foo Foo9757.foo

    let tryGetFoo (foo: Foo9758) : Foo9757 option =
        match foo with
        | Foo9758.Foo foo -> Some foo
        | Foo9758.Bar -> None

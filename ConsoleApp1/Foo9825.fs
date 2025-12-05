namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9825 =
    | Foo of Foo9824
    | Bar

[<RequireQualifiedAccess>]
module Foo9825 =
    let foo: Foo9825 = Foo9825.Foo Foo9824.foo

    let tryGetFoo (foo: Foo9825) : Foo9824 option =
        match foo with
        | Foo9825.Foo foo -> Some foo
        | Foo9825.Bar -> None

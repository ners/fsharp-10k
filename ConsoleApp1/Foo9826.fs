namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9826 =
    | Foo of Foo9825
    | Bar

[<RequireQualifiedAccess>]
module Foo9826 =
    let foo: Foo9826 = Foo9826.Foo Foo9825.foo

    let tryGetFoo (foo: Foo9826) : Foo9825 option =
        match foo with
        | Foo9826.Foo foo -> Some foo
        | Foo9826.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9953 =
    | Foo of Foo9952
    | Bar

[<RequireQualifiedAccess>]
module Foo9953 =
    let foo: Foo9953 = Foo9953.Foo Foo9952.foo

    let tryGetFoo (foo: Foo9953) : Foo9952 option =
        match foo with
        | Foo9953.Foo foo -> Some foo
        | Foo9953.Bar -> None

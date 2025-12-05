namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9158 =
    | Foo of Foo9157
    | Bar

[<RequireQualifiedAccess>]
module Foo9158 =
    let foo: Foo9158 = Foo9158.Foo Foo9157.foo

    let tryGetFoo (foo: Foo9158) : Foo9157 option =
        match foo with
        | Foo9158.Foo foo -> Some foo
        | Foo9158.Bar -> None

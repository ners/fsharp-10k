namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9184 =
    | Foo of Foo9183
    | Bar

[<RequireQualifiedAccess>]
module Foo9184 =
    let foo: Foo9184 = Foo9184.Foo Foo9183.foo

    let tryGetFoo (foo: Foo9184) : Foo9183 option =
        match foo with
        | Foo9184.Foo foo -> Some foo
        | Foo9184.Bar -> None

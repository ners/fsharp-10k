namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9019 =
    | Foo of Foo9018
    | Bar

[<RequireQualifiedAccess>]
module Foo9019 =
    let foo: Foo9019 = Foo9019.Foo Foo9018.foo

    let tryGetFoo (foo: Foo9019) : Foo9018 option =
        match foo with
        | Foo9019.Foo foo -> Some foo
        | Foo9019.Bar -> None

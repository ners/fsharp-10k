namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9152 =
    | Foo of Foo9151
    | Bar

[<RequireQualifiedAccess>]
module Foo9152 =
    let foo: Foo9152 = Foo9152.Foo Foo9151.foo

    let tryGetFoo (foo: Foo9152) : Foo9151 option =
        match foo with
        | Foo9152.Foo foo -> Some foo
        | Foo9152.Bar -> None

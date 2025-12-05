namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9116 =
    | Foo of Foo9115
    | Bar

[<RequireQualifiedAccess>]
module Foo9116 =
    let foo: Foo9116 = Foo9116.Foo Foo9115.foo

    let tryGetFoo (foo: Foo9116) : Foo9115 option =
        match foo with
        | Foo9116.Foo foo -> Some foo
        | Foo9116.Bar -> None

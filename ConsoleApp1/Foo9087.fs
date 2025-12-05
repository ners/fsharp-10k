namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9087 =
    | Foo of Foo9086
    | Bar

[<RequireQualifiedAccess>]
module Foo9087 =
    let foo: Foo9087 = Foo9087.Foo Foo9086.foo

    let tryGetFoo (foo: Foo9087) : Foo9086 option =
        match foo with
        | Foo9087.Foo foo -> Some foo
        | Foo9087.Bar -> None

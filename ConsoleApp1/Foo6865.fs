namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6865 =
    | Foo of Foo6864
    | Bar

[<RequireQualifiedAccess>]
module Foo6865 =
    let foo: Foo6865 = Foo6865.Foo Foo6864.foo

    let tryGetFoo (foo: Foo6865) : Foo6864 option =
        match foo with
        | Foo6865.Foo foo -> Some foo
        | Foo6865.Bar -> None

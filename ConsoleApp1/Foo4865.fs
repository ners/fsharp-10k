namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4865 =
    | Foo of Foo4864
    | Bar

[<RequireQualifiedAccess>]
module Foo4865 =
    let foo: Foo4865 = Foo4865.Foo Foo4864.foo

    let tryGetFoo (foo: Foo4865) : Foo4864 option =
        match foo with
        | Foo4865.Foo foo -> Some foo
        | Foo4865.Bar -> None

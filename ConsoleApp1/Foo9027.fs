namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9027 =
    | Foo of Foo9026
    | Bar

[<RequireQualifiedAccess>]
module Foo9027 =
    let foo: Foo9027 = Foo9027.Foo Foo9026.foo

    let tryGetFoo (foo: Foo9027) : Foo9026 option =
        match foo with
        | Foo9027.Foo foo -> Some foo
        | Foo9027.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9214 =
    | Foo of Foo9213
    | Bar

[<RequireQualifiedAccess>]
module Foo9214 =
    let foo: Foo9214 = Foo9214.Foo Foo9213.foo

    let tryGetFoo (foo: Foo9214) : Foo9213 option =
        match foo with
        | Foo9214.Foo foo -> Some foo
        | Foo9214.Bar -> None

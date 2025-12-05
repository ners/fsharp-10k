namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9294 =
    | Foo of Foo9293
    | Bar

[<RequireQualifiedAccess>]
module Foo9294 =
    let foo: Foo9294 = Foo9294.Foo Foo9293.foo

    let tryGetFoo (foo: Foo9294) : Foo9293 option =
        match foo with
        | Foo9294.Foo foo -> Some foo
        | Foo9294.Bar -> None

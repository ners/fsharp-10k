namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9344 =
    | Foo of Foo9343
    | Bar

[<RequireQualifiedAccess>]
module Foo9344 =
    let foo: Foo9344 = Foo9344.Foo Foo9343.foo

    let tryGetFoo (foo: Foo9344) : Foo9343 option =
        match foo with
        | Foo9344.Foo foo -> Some foo
        | Foo9344.Bar -> None

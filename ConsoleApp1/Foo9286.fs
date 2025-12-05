namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9286 =
    | Foo of Foo9285
    | Bar

[<RequireQualifiedAccess>]
module Foo9286 =
    let foo: Foo9286 = Foo9286.Foo Foo9285.foo

    let tryGetFoo (foo: Foo9286) : Foo9285 option =
        match foo with
        | Foo9286.Foo foo -> Some foo
        | Foo9286.Bar -> None

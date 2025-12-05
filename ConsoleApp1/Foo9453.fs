namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9453 =
    | Foo of Foo9452
    | Bar

[<RequireQualifiedAccess>]
module Foo9453 =
    let foo: Foo9453 = Foo9453.Foo Foo9452.foo

    let tryGetFoo (foo: Foo9453) : Foo9452 option =
        match foo with
        | Foo9453.Foo foo -> Some foo
        | Foo9453.Bar -> None

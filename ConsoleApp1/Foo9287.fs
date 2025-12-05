namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9287 =
    | Foo of Foo9286
    | Bar

[<RequireQualifiedAccess>]
module Foo9287 =
    let foo: Foo9287 = Foo9287.Foo Foo9286.foo

    let tryGetFoo (foo: Foo9287) : Foo9286 option =
        match foo with
        | Foo9287.Foo foo -> Some foo
        | Foo9287.Bar -> None

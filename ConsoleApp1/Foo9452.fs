namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9452 =
    | Foo of Foo9451
    | Bar

[<RequireQualifiedAccess>]
module Foo9452 =
    let foo: Foo9452 = Foo9452.Foo Foo9451.foo

    let tryGetFoo (foo: Foo9452) : Foo9451 option =
        match foo with
        | Foo9452.Foo foo -> Some foo
        | Foo9452.Bar -> None

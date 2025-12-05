namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9300 =
    | Foo of Foo9299
    | Bar

[<RequireQualifiedAccess>]
module Foo9300 =
    let foo: Foo9300 = Foo9300.Foo Foo9299.foo

    let tryGetFoo (foo: Foo9300) : Foo9299 option =
        match foo with
        | Foo9300.Foo foo -> Some foo
        | Foo9300.Bar -> None

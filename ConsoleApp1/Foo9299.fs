namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9299 =
    | Foo of Foo9298
    | Bar

[<RequireQualifiedAccess>]
module Foo9299 =
    let foo: Foo9299 = Foo9299.Foo Foo9298.foo

    let tryGetFoo (foo: Foo9299) : Foo9298 option =
        match foo with
        | Foo9299.Foo foo -> Some foo
        | Foo9299.Bar -> None

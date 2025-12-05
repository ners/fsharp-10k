namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9482 =
    | Foo of Foo9481
    | Bar

[<RequireQualifiedAccess>]
module Foo9482 =
    let foo: Foo9482 = Foo9482.Foo Foo9481.foo

    let tryGetFoo (foo: Foo9482) : Foo9481 option =
        match foo with
        | Foo9482.Foo foo -> Some foo
        | Foo9482.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9498 =
    | Foo of Foo9497
    | Bar

[<RequireQualifiedAccess>]
module Foo9498 =
    let foo: Foo9498 = Foo9498.Foo Foo9497.foo

    let tryGetFoo (foo: Foo9498) : Foo9497 option =
        match foo with
        | Foo9498.Foo foo -> Some foo
        | Foo9498.Bar -> None

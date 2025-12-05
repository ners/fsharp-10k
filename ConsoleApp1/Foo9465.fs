namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9465 =
    | Foo of Foo9464
    | Bar

[<RequireQualifiedAccess>]
module Foo9465 =
    let foo: Foo9465 = Foo9465.Foo Foo9464.foo

    let tryGetFoo (foo: Foo9465) : Foo9464 option =
        match foo with
        | Foo9465.Foo foo -> Some foo
        | Foo9465.Bar -> None

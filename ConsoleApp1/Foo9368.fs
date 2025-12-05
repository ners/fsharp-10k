namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9368 =
    | Foo of Foo9367
    | Bar

[<RequireQualifiedAccess>]
module Foo9368 =
    let foo: Foo9368 = Foo9368.Foo Foo9367.foo

    let tryGetFoo (foo: Foo9368) : Foo9367 option =
        match foo with
        | Foo9368.Foo foo -> Some foo
        | Foo9368.Bar -> None

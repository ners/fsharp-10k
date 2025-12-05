namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9357 =
    | Foo of Foo9356
    | Bar

[<RequireQualifiedAccess>]
module Foo9357 =
    let foo: Foo9357 = Foo9357.Foo Foo9356.foo

    let tryGetFoo (foo: Foo9357) : Foo9356 option =
        match foo with
        | Foo9357.Foo foo -> Some foo
        | Foo9357.Bar -> None

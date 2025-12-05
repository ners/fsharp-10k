namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9426 =
    | Foo of Foo9425
    | Bar

[<RequireQualifiedAccess>]
module Foo9426 =
    let foo: Foo9426 = Foo9426.Foo Foo9425.foo

    let tryGetFoo (foo: Foo9426) : Foo9425 option =
        match foo with
        | Foo9426.Foo foo -> Some foo
        | Foo9426.Bar -> None

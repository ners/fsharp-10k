namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9409 =
    | Foo of Foo9408
    | Bar

[<RequireQualifiedAccess>]
module Foo9409 =
    let foo: Foo9409 = Foo9409.Foo Foo9408.foo

    let tryGetFoo (foo: Foo9409) : Foo9408 option =
        match foo with
        | Foo9409.Foo foo -> Some foo
        | Foo9409.Bar -> None

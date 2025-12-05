namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9909 =
    | Foo of Foo9908
    | Bar

[<RequireQualifiedAccess>]
module Foo9909 =
    let foo: Foo9909 = Foo9909.Foo Foo9908.foo

    let tryGetFoo (foo: Foo9909) : Foo9908 option =
        match foo with
        | Foo9909.Foo foo -> Some foo
        | Foo9909.Bar -> None

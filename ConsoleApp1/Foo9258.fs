namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9258 =
    | Foo of Foo9257
    | Bar

[<RequireQualifiedAccess>]
module Foo9258 =
    let foo: Foo9258 = Foo9258.Foo Foo9257.foo

    let tryGetFoo (foo: Foo9258) : Foo9257 option =
        match foo with
        | Foo9258.Foo foo -> Some foo
        | Foo9258.Bar -> None

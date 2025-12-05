namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9244 =
    | Foo of Foo9243
    | Bar

[<RequireQualifiedAccess>]
module Foo9244 =
    let foo: Foo9244 = Foo9244.Foo Foo9243.foo

    let tryGetFoo (foo: Foo9244) : Foo9243 option =
        match foo with
        | Foo9244.Foo foo -> Some foo
        | Foo9244.Bar -> None

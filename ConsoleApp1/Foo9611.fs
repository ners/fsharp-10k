namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9611 =
    | Foo of Foo9610
    | Bar

[<RequireQualifiedAccess>]
module Foo9611 =
    let foo: Foo9611 = Foo9611.Foo Foo9610.foo

    let tryGetFoo (foo: Foo9611) : Foo9610 option =
        match foo with
        | Foo9611.Foo foo -> Some foo
        | Foo9611.Bar -> None

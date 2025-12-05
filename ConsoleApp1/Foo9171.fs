namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9171 =
    | Foo of Foo9170
    | Bar

[<RequireQualifiedAccess>]
module Foo9171 =
    let foo: Foo9171 = Foo9171.Foo Foo9170.foo

    let tryGetFoo (foo: Foo9171) : Foo9170 option =
        match foo with
        | Foo9171.Foo foo -> Some foo
        | Foo9171.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9245 =
    | Foo of Foo9244
    | Bar

[<RequireQualifiedAccess>]
module Foo9245 =
    let foo: Foo9245 = Foo9245.Foo Foo9244.foo

    let tryGetFoo (foo: Foo9245) : Foo9244 option =
        match foo with
        | Foo9245.Foo foo -> Some foo
        | Foo9245.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9335 =
    | Foo of Foo9334
    | Bar

[<RequireQualifiedAccess>]
module Foo9335 =
    let foo: Foo9335 = Foo9335.Foo Foo9334.foo

    let tryGetFoo (foo: Foo9335) : Foo9334 option =
        match foo with
        | Foo9335.Foo foo -> Some foo
        | Foo9335.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9379 =
    | Foo of Foo9378
    | Bar

[<RequireQualifiedAccess>]
module Foo9379 =
    let foo: Foo9379 = Foo9379.Foo Foo9378.foo

    let tryGetFoo (foo: Foo9379) : Foo9378 option =
        match foo with
        | Foo9379.Foo foo -> Some foo
        | Foo9379.Bar -> None

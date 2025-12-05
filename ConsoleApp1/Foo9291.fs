namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9291 =
    | Foo of Foo9290
    | Bar

[<RequireQualifiedAccess>]
module Foo9291 =
    let foo: Foo9291 = Foo9291.Foo Foo9290.foo

    let tryGetFoo (foo: Foo9291) : Foo9290 option =
        match foo with
        | Foo9291.Foo foo -> Some foo
        | Foo9291.Bar -> None

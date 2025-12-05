namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9319 =
    | Foo of Foo9318
    | Bar

[<RequireQualifiedAccess>]
module Foo9319 =
    let foo: Foo9319 = Foo9319.Foo Foo9318.foo

    let tryGetFoo (foo: Foo9319) : Foo9318 option =
        match foo with
        | Foo9319.Foo foo -> Some foo
        | Foo9319.Bar -> None

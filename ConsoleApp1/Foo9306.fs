namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9306 =
    | Foo of Foo9305
    | Bar

[<RequireQualifiedAccess>]
module Foo9306 =
    let foo: Foo9306 = Foo9306.Foo Foo9305.foo

    let tryGetFoo (foo: Foo9306) : Foo9305 option =
        match foo with
        | Foo9306.Foo foo -> Some foo
        | Foo9306.Bar -> None

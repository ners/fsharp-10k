namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4050 =
    | Foo of Foo4049
    | Bar

[<RequireQualifiedAccess>]
module Foo4050 =
    let foo: Foo4050 = Foo4050.Foo Foo4049.foo

    let tryGetFoo (foo: Foo4050) : Foo4049 option =
        match foo with
        | Foo4050.Foo foo -> Some foo
        | Foo4050.Bar -> None

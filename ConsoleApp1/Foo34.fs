namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo34 =
    | Foo of Foo33
    | Bar

[<RequireQualifiedAccess>]
module Foo34 =
    let foo: Foo34 = Foo34.Foo Foo33.foo

    let tryGetFoo (foo: Foo34) : Foo33 option =
        match foo with
        | Foo34.Foo foo -> Some foo
        | Foo34.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo901 =
    | Foo of Foo900
    | Bar

[<RequireQualifiedAccess>]
module Foo901 =
    let foo: Foo901 = Foo901.Foo Foo900.foo

    let tryGetFoo (foo: Foo901) : Foo900 option =
        match foo with
        | Foo901.Foo foo -> Some foo
        | Foo901.Bar -> None

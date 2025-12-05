namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo76 =
    | Foo of Foo75
    | Bar

[<RequireQualifiedAccess>]
module Foo76 =
    let foo: Foo76 = Foo76.Foo Foo75.foo

    let tryGetFoo (foo: Foo76) : Foo75 option =
        match foo with
        | Foo76.Foo foo -> Some foo
        | Foo76.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo223 =
    | Foo of Foo222
    | Bar

[<RequireQualifiedAccess>]
module Foo223 =
    let foo: Foo223 = Foo223.Foo Foo222.foo

    let tryGetFoo (foo: Foo223) : Foo222 option =
        match foo with
        | Foo223.Foo foo -> Some foo
        | Foo223.Bar -> None

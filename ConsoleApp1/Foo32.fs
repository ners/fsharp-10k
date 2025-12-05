namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo32 =
    | Foo of Foo31
    | Bar

[<RequireQualifiedAccess>]
module Foo32 =
    let foo: Foo32 = Foo32.Foo Foo31.foo

    let tryGetFoo (foo: Foo32) : Foo31 option =
        match foo with
        | Foo32.Foo foo -> Some foo
        | Foo32.Bar -> None

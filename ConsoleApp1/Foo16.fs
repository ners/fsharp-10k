namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo16 =
    | Foo of Foo15
    | Bar

[<RequireQualifiedAccess>]
module Foo16 =
    let foo: Foo16 = Foo16.Foo Foo15.foo

    let tryGetFoo (foo: Foo16) : Foo15 option =
        match foo with
        | Foo16.Foo foo -> Some foo
        | Foo16.Bar -> None

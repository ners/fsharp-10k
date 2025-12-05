namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo97 =
    | Foo of Foo96
    | Bar

[<RequireQualifiedAccess>]
module Foo97 =
    let foo: Foo97 = Foo97.Foo Foo96.foo

    let tryGetFoo (foo: Foo97) : Foo96 option =
        match foo with
        | Foo97.Foo foo -> Some foo
        | Foo97.Bar -> None

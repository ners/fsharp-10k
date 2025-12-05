namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo642 =
    | Foo of Foo641
    | Bar

[<RequireQualifiedAccess>]
module Foo642 =
    let foo: Foo642 = Foo642.Foo Foo641.foo

    let tryGetFoo (foo: Foo642) : Foo641 option =
        match foo with
        | Foo642.Foo foo -> Some foo
        | Foo642.Bar -> None

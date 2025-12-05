namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo688 =
    | Foo of Foo687
    | Bar

[<RequireQualifiedAccess>]
module Foo688 =
    let foo: Foo688 = Foo688.Foo Foo687.foo

    let tryGetFoo (foo: Foo688) : Foo687 option =
        match foo with
        | Foo688.Foo foo -> Some foo
        | Foo688.Bar -> None

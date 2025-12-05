namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo699 =
    | Foo of Foo698
    | Bar

[<RequireQualifiedAccess>]
module Foo699 =
    let foo: Foo699 = Foo699.Foo Foo698.foo

    let tryGetFoo (foo: Foo699) : Foo698 option =
        match foo with
        | Foo699.Foo foo -> Some foo
        | Foo699.Bar -> None

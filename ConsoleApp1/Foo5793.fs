namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5793 =
    | Foo of Foo5792
    | Bar

[<RequireQualifiedAccess>]
module Foo5793 =
    let foo: Foo5793 = Foo5793.Foo Foo5792.foo

    let tryGetFoo (foo: Foo5793) : Foo5792 option =
        match foo with
        | Foo5793.Foo foo -> Some foo
        | Foo5793.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5757 =
    | Foo of Foo5756
    | Bar

[<RequireQualifiedAccess>]
module Foo5757 =
    let foo: Foo5757 = Foo5757.Foo Foo5756.foo

    let tryGetFoo (foo: Foo5757) : Foo5756 option =
        match foo with
        | Foo5757.Foo foo -> Some foo
        | Foo5757.Bar -> None

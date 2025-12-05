namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5705 =
    | Foo of Foo5704
    | Bar

[<RequireQualifiedAccess>]
module Foo5705 =
    let foo: Foo5705 = Foo5705.Foo Foo5704.foo

    let tryGetFoo (foo: Foo5705) : Foo5704 option =
        match foo with
        | Foo5705.Foo foo -> Some foo
        | Foo5705.Bar -> None

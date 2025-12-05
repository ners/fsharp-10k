namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5972 =
    | Foo of Foo5971
    | Bar

[<RequireQualifiedAccess>]
module Foo5972 =
    let foo: Foo5972 = Foo5972.Foo Foo5971.foo

    let tryGetFoo (foo: Foo5972) : Foo5971 option =
        match foo with
        | Foo5972.Foo foo -> Some foo
        | Foo5972.Bar -> None

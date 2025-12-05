namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5906 =
    | Foo of Foo5905
    | Bar

[<RequireQualifiedAccess>]
module Foo5906 =
    let foo: Foo5906 = Foo5906.Foo Foo5905.foo

    let tryGetFoo (foo: Foo5906) : Foo5905 option =
        match foo with
        | Foo5906.Foo foo -> Some foo
        | Foo5906.Bar -> None

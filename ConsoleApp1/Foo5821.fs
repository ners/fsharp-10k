namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5821 =
    | Foo of Foo5820
    | Bar

[<RequireQualifiedAccess>]
module Foo5821 =
    let foo: Foo5821 = Foo5821.Foo Foo5820.foo

    let tryGetFoo (foo: Foo5821) : Foo5820 option =
        match foo with
        | Foo5821.Foo foo -> Some foo
        | Foo5821.Bar -> None

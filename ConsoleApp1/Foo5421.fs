namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5421 =
    | Foo of Foo5420
    | Bar

[<RequireQualifiedAccess>]
module Foo5421 =
    let foo: Foo5421 = Foo5421.Foo Foo5420.foo

    let tryGetFoo (foo: Foo5421) : Foo5420 option =
        match foo with
        | Foo5421.Foo foo -> Some foo
        | Foo5421.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5050 =
    | Foo of Foo5049
    | Bar

[<RequireQualifiedAccess>]
module Foo5050 =
    let foo: Foo5050 = Foo5050.Foo Foo5049.foo

    let tryGetFoo (foo: Foo5050) : Foo5049 option =
        match foo with
        | Foo5050.Foo foo -> Some foo
        | Foo5050.Bar -> None

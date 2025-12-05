namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5770 =
    | Foo of Foo5769
    | Bar

[<RequireQualifiedAccess>]
module Foo5770 =
    let foo: Foo5770 = Foo5770.Foo Foo5769.foo

    let tryGetFoo (foo: Foo5770) : Foo5769 option =
        match foo with
        | Foo5770.Foo foo -> Some foo
        | Foo5770.Bar -> None

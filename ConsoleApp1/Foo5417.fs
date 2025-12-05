namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5417 =
    | Foo of Foo5416
    | Bar

[<RequireQualifiedAccess>]
module Foo5417 =
    let foo: Foo5417 = Foo5417.Foo Foo5416.foo

    let tryGetFoo (foo: Foo5417) : Foo5416 option =
        match foo with
        | Foo5417.Foo foo -> Some foo
        | Foo5417.Bar -> None

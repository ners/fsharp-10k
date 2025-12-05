namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5364 =
    | Foo of Foo5363
    | Bar

[<RequireQualifiedAccess>]
module Foo5364 =
    let foo: Foo5364 = Foo5364.Foo Foo5363.foo

    let tryGetFoo (foo: Foo5364) : Foo5363 option =
        match foo with
        | Foo5364.Foo foo -> Some foo
        | Foo5364.Bar -> None

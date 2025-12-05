namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5386 =
    | Foo of Foo5385
    | Bar

[<RequireQualifiedAccess>]
module Foo5386 =
    let foo: Foo5386 = Foo5386.Foo Foo5385.foo

    let tryGetFoo (foo: Foo5386) : Foo5385 option =
        match foo with
        | Foo5386.Foo foo -> Some foo
        | Foo5386.Bar -> None

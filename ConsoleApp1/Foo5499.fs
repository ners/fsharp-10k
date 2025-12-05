namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5499 =
    | Foo of Foo5498
    | Bar

[<RequireQualifiedAccess>]
module Foo5499 =
    let foo: Foo5499 = Foo5499.Foo Foo5498.foo

    let tryGetFoo (foo: Foo5499) : Foo5498 option =
        match foo with
        | Foo5499.Foo foo -> Some foo
        | Foo5499.Bar -> None

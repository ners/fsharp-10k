namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5715 =
    | Foo of Foo5714
    | Bar

[<RequireQualifiedAccess>]
module Foo5715 =
    let foo: Foo5715 = Foo5715.Foo Foo5714.foo

    let tryGetFoo (foo: Foo5715) : Foo5714 option =
        match foo with
        | Foo5715.Foo foo -> Some foo
        | Foo5715.Bar -> None

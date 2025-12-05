namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5426 =
    | Foo of Foo5425
    | Bar

[<RequireQualifiedAccess>]
module Foo5426 =
    let foo: Foo5426 = Foo5426.Foo Foo5425.foo

    let tryGetFoo (foo: Foo5426) : Foo5425 option =
        match foo with
        | Foo5426.Foo foo -> Some foo
        | Foo5426.Bar -> None

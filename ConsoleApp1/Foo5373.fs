namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5373 =
    | Foo of Foo5372
    | Bar

[<RequireQualifiedAccess>]
module Foo5373 =
    let foo: Foo5373 = Foo5373.Foo Foo5372.foo

    let tryGetFoo (foo: Foo5373) : Foo5372 option =
        match foo with
        | Foo5373.Foo foo -> Some foo
        | Foo5373.Bar -> None

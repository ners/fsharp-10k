namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo473 =
    | Foo of Foo472
    | Bar

[<RequireQualifiedAccess>]
module Foo473 =
    let foo: Foo473 = Foo473.Foo Foo472.foo

    let tryGetFoo (foo: Foo473) : Foo472 option =
        match foo with
        | Foo473.Foo foo -> Some foo
        | Foo473.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4821 =
    | Foo of Foo4820
    | Bar

[<RequireQualifiedAccess>]
module Foo4821 =
    let foo: Foo4821 = Foo4821.Foo Foo4820.foo

    let tryGetFoo (foo: Foo4821) : Foo4820 option =
        match foo with
        | Foo4821.Foo foo -> Some foo
        | Foo4821.Bar -> None

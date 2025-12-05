namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5966 =
    | Foo of Foo5965
    | Bar

[<RequireQualifiedAccess>]
module Foo5966 =
    let foo: Foo5966 = Foo5966.Foo Foo5965.foo

    let tryGetFoo (foo: Foo5966) : Foo5965 option =
        match foo with
        | Foo5966.Foo foo -> Some foo
        | Foo5966.Bar -> None

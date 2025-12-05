namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5965 =
    | Foo of Foo5964
    | Bar

[<RequireQualifiedAccess>]
module Foo5965 =
    let foo: Foo5965 = Foo5965.Foo Foo5964.foo

    let tryGetFoo (foo: Foo5965) : Foo5964 option =
        match foo with
        | Foo5965.Foo foo -> Some foo
        | Foo5965.Bar -> None

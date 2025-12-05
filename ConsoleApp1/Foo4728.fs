namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4728 =
    | Foo of Foo4727
    | Bar

[<RequireQualifiedAccess>]
module Foo4728 =
    let foo: Foo4728 = Foo4728.Foo Foo4727.foo

    let tryGetFoo (foo: Foo4728) : Foo4727 option =
        match foo with
        | Foo4728.Foo foo -> Some foo
        | Foo4728.Bar -> None

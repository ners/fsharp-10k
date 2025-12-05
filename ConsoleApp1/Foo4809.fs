namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4809 =
    | Foo of Foo4808
    | Bar

[<RequireQualifiedAccess>]
module Foo4809 =
    let foo: Foo4809 = Foo4809.Foo Foo4808.foo

    let tryGetFoo (foo: Foo4809) : Foo4808 option =
        match foo with
        | Foo4809.Foo foo -> Some foo
        | Foo4809.Bar -> None

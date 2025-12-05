namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4645 =
    | Foo of Foo4644
    | Bar

[<RequireQualifiedAccess>]
module Foo4645 =
    let foo: Foo4645 = Foo4645.Foo Foo4644.foo

    let tryGetFoo (foo: Foo4645) : Foo4644 option =
        match foo with
        | Foo4645.Foo foo -> Some foo
        | Foo4645.Bar -> None

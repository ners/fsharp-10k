namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4495 =
    | Foo of Foo4494
    | Bar

[<RequireQualifiedAccess>]
module Foo4495 =
    let foo: Foo4495 = Foo4495.Foo Foo4494.foo

    let tryGetFoo (foo: Foo4495) : Foo4494 option =
        match foo with
        | Foo4495.Foo foo -> Some foo
        | Foo4495.Bar -> None

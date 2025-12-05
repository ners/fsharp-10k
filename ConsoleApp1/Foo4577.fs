namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4577 =
    | Foo of Foo4576
    | Bar

[<RequireQualifiedAccess>]
module Foo4577 =
    let foo: Foo4577 = Foo4577.Foo Foo4576.foo

    let tryGetFoo (foo: Foo4577) : Foo4576 option =
        match foo with
        | Foo4577.Foo foo -> Some foo
        | Foo4577.Bar -> None

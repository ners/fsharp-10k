namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4467 =
    | Foo of Foo4466
    | Bar

[<RequireQualifiedAccess>]
module Foo4467 =
    let foo: Foo4467 = Foo4467.Foo Foo4466.foo

    let tryGetFoo (foo: Foo4467) : Foo4466 option =
        match foo with
        | Foo4467.Foo foo -> Some foo
        | Foo4467.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4727 =
    | Foo of Foo4726
    | Bar

[<RequireQualifiedAccess>]
module Foo4727 =
    let foo: Foo4727 = Foo4727.Foo Foo4726.foo

    let tryGetFoo (foo: Foo4727) : Foo4726 option =
        match foo with
        | Foo4727.Foo foo -> Some foo
        | Foo4727.Bar -> None

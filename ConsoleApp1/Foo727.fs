namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo727 =
    | Foo of Foo726
    | Bar

[<RequireQualifiedAccess>]
module Foo727 =
    let foo: Foo727 = Foo727.Foo Foo726.foo

    let tryGetFoo (foo: Foo727) : Foo726 option =
        match foo with
        | Foo727.Foo foo -> Some foo
        | Foo727.Bar -> None

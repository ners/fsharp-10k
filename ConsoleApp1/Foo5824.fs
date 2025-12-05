namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5824 =
    | Foo of Foo5823
    | Bar

[<RequireQualifiedAccess>]
module Foo5824 =
    let foo: Foo5824 = Foo5824.Foo Foo5823.foo

    let tryGetFoo (foo: Foo5824) : Foo5823 option =
        match foo with
        | Foo5824.Foo foo -> Some foo
        | Foo5824.Bar -> None

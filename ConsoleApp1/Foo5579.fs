namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5579 =
    | Foo of Foo5578
    | Bar

[<RequireQualifiedAccess>]
module Foo5579 =
    let foo: Foo5579 = Foo5579.Foo Foo5578.foo

    let tryGetFoo (foo: Foo5579) : Foo5578 option =
        match foo with
        | Foo5579.Foo foo -> Some foo
        | Foo5579.Bar -> None

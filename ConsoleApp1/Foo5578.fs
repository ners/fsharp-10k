namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5578 =
    | Foo of Foo5577
    | Bar

[<RequireQualifiedAccess>]
module Foo5578 =
    let foo: Foo5578 = Foo5578.Foo Foo5577.foo

    let tryGetFoo (foo: Foo5578) : Foo5577 option =
        match foo with
        | Foo5578.Foo foo -> Some foo
        | Foo5578.Bar -> None

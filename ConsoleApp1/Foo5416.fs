namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5416 =
    | Foo of Foo5415
    | Bar

[<RequireQualifiedAccess>]
module Foo5416 =
    let foo: Foo5416 = Foo5416.Foo Foo5415.foo

    let tryGetFoo (foo: Foo5416) : Foo5415 option =
        match foo with
        | Foo5416.Foo foo -> Some foo
        | Foo5416.Bar -> None

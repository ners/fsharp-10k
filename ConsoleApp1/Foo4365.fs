namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4365 =
    | Foo of Foo4364
    | Bar

[<RequireQualifiedAccess>]
module Foo4365 =
    let foo: Foo4365 = Foo4365.Foo Foo4364.foo

    let tryGetFoo (foo: Foo4365) : Foo4364 option =
        match foo with
        | Foo4365.Foo foo -> Some foo
        | Foo4365.Bar -> None

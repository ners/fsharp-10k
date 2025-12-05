namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4293 =
    | Foo of Foo4292
    | Bar

[<RequireQualifiedAccess>]
module Foo4293 =
    let foo: Foo4293 = Foo4293.Foo Foo4292.foo

    let tryGetFoo (foo: Foo4293) : Foo4292 option =
        match foo with
        | Foo4293.Foo foo -> Some foo
        | Foo4293.Bar -> None

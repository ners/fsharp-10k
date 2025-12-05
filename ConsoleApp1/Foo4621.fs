namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4621 =
    | Foo of Foo4620
    | Bar

[<RequireQualifiedAccess>]
module Foo4621 =
    let foo: Foo4621 = Foo4621.Foo Foo4620.foo

    let tryGetFoo (foo: Foo4621) : Foo4620 option =
        match foo with
        | Foo4621.Foo foo -> Some foo
        | Foo4621.Bar -> None

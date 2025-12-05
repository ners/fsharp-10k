namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4622 =
    | Foo of Foo4621
    | Bar

[<RequireQualifiedAccess>]
module Foo4622 =
    let foo: Foo4622 = Foo4622.Foo Foo4621.foo

    let tryGetFoo (foo: Foo4622) : Foo4621 option =
        match foo with
        | Foo4622.Foo foo -> Some foo
        | Foo4622.Bar -> None

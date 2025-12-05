namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4591 =
    | Foo of Foo4590
    | Bar

[<RequireQualifiedAccess>]
module Foo4591 =
    let foo: Foo4591 = Foo4591.Foo Foo4590.foo

    let tryGetFoo (foo: Foo4591) : Foo4590 option =
        match foo with
        | Foo4591.Foo foo -> Some foo
        | Foo4591.Bar -> None

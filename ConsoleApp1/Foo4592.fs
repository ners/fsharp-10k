namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4592 =
    | Foo of Foo4591
    | Bar

[<RequireQualifiedAccess>]
module Foo4592 =
    let foo: Foo4592 = Foo4592.Foo Foo4591.foo

    let tryGetFoo (foo: Foo4592) : Foo4591 option =
        match foo with
        | Foo4592.Foo foo -> Some foo
        | Foo4592.Bar -> None

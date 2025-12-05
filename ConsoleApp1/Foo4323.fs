namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4323 =
    | Foo of Foo4322
    | Bar

[<RequireQualifiedAccess>]
module Foo4323 =
    let foo: Foo4323 = Foo4323.Foo Foo4322.foo

    let tryGetFoo (foo: Foo4323) : Foo4322 option =
        match foo with
        | Foo4323.Foo foo -> Some foo
        | Foo4323.Bar -> None

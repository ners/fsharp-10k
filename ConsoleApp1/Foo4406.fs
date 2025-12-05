namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4406 =
    | Foo of Foo4405
    | Bar

[<RequireQualifiedAccess>]
module Foo4406 =
    let foo: Foo4406 = Foo4406.Foo Foo4405.foo

    let tryGetFoo (foo: Foo4406) : Foo4405 option =
        match foo with
        | Foo4406.Foo foo -> Some foo
        | Foo4406.Bar -> None

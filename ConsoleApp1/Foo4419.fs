namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4419 =
    | Foo of Foo4418
    | Bar

[<RequireQualifiedAccess>]
module Foo4419 =
    let foo: Foo4419 = Foo4419.Foo Foo4418.foo

    let tryGetFoo (foo: Foo4419) : Foo4418 option =
        match foo with
        | Foo4419.Foo foo -> Some foo
        | Foo4419.Bar -> None

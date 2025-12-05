namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4485 =
    | Foo of Foo4484
    | Bar

[<RequireQualifiedAccess>]
module Foo4485 =
    let foo: Foo4485 = Foo4485.Foo Foo4484.foo

    let tryGetFoo (foo: Foo4485) : Foo4484 option =
        match foo with
        | Foo4485.Foo foo -> Some foo
        | Foo4485.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4422 =
    | Foo of Foo4421
    | Bar

[<RequireQualifiedAccess>]
module Foo4422 =
    let foo: Foo4422 = Foo4422.Foo Foo4421.foo

    let tryGetFoo (foo: Foo4422) : Foo4421 option =
        match foo with
        | Foo4422.Foo foo -> Some foo
        | Foo4422.Bar -> None

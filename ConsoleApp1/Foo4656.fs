namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4656 =
    | Foo of Foo4655
    | Bar

[<RequireQualifiedAccess>]
module Foo4656 =
    let foo: Foo4656 = Foo4656.Foo Foo4655.foo

    let tryGetFoo (foo: Foo4656) : Foo4655 option =
        match foo with
        | Foo4656.Foo foo -> Some foo
        | Foo4656.Bar -> None

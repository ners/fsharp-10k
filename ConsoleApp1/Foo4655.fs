namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4655 =
    | Foo of Foo4654
    | Bar

[<RequireQualifiedAccess>]
module Foo4655 =
    let foo: Foo4655 = Foo4655.Foo Foo4654.foo

    let tryGetFoo (foo: Foo4655) : Foo4654 option =
        match foo with
        | Foo4655.Foo foo -> Some foo
        | Foo4655.Bar -> None

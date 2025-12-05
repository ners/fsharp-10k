namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4838 =
    | Foo of Foo4837
    | Bar

[<RequireQualifiedAccess>]
module Foo4838 =
    let foo: Foo4838 = Foo4838.Foo Foo4837.foo

    let tryGetFoo (foo: Foo4838) : Foo4837 option =
        match foo with
        | Foo4838.Foo foo -> Some foo
        | Foo4838.Bar -> None

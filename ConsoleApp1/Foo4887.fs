namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4887 =
    | Foo of Foo4886
    | Bar

[<RequireQualifiedAccess>]
module Foo4887 =
    let foo: Foo4887 = Foo4887.Foo Foo4886.foo

    let tryGetFoo (foo: Foo4887) : Foo4886 option =
        match foo with
        | Foo4887.Foo foo -> Some foo
        | Foo4887.Bar -> None

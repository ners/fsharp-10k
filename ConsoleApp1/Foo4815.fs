namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4815 =
    | Foo of Foo4814
    | Bar

[<RequireQualifiedAccess>]
module Foo4815 =
    let foo: Foo4815 = Foo4815.Foo Foo4814.foo

    let tryGetFoo (foo: Foo4815) : Foo4814 option =
        match foo with
        | Foo4815.Foo foo -> Some foo
        | Foo4815.Bar -> None

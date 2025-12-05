namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4934 =
    | Foo of Foo4933
    | Bar

[<RequireQualifiedAccess>]
module Foo4934 =
    let foo: Foo4934 = Foo4934.Foo Foo4933.foo

    let tryGetFoo (foo: Foo4934) : Foo4933 option =
        match foo with
        | Foo4934.Foo foo -> Some foo
        | Foo4934.Bar -> None

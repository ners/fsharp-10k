namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4791 =
    | Foo of Foo4790
    | Bar

[<RequireQualifiedAccess>]
module Foo4791 =
    let foo: Foo4791 = Foo4791.Foo Foo4790.foo

    let tryGetFoo (foo: Foo4791) : Foo4790 option =
        match foo with
        | Foo4791.Foo foo -> Some foo
        | Foo4791.Bar -> None

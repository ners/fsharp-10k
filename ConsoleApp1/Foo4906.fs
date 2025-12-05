namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4906 =
    | Foo of Foo4905
    | Bar

[<RequireQualifiedAccess>]
module Foo4906 =
    let foo: Foo4906 = Foo4906.Foo Foo4905.foo

    let tryGetFoo (foo: Foo4906) : Foo4905 option =
        match foo with
        | Foo4906.Foo foo -> Some foo
        | Foo4906.Bar -> None

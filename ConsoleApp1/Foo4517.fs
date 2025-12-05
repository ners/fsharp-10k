namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4517 =
    | Foo of Foo4516
    | Bar

[<RequireQualifiedAccess>]
module Foo4517 =
    let foo: Foo4517 = Foo4517.Foo Foo4516.foo

    let tryGetFoo (foo: Foo4517) : Foo4516 option =
        match foo with
        | Foo4517.Foo foo -> Some foo
        | Foo4517.Bar -> None

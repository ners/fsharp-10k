namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4943 =
    | Foo of Foo4942
    | Bar

[<RequireQualifiedAccess>]
module Foo4943 =
    let foo: Foo4943 = Foo4943.Foo Foo4942.foo

    let tryGetFoo (foo: Foo4943) : Foo4942 option =
        match foo with
        | Foo4943.Foo foo -> Some foo
        | Foo4943.Bar -> None

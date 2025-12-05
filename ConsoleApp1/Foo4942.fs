namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4942 =
    | Foo of Foo4941
    | Bar

[<RequireQualifiedAccess>]
module Foo4942 =
    let foo: Foo4942 = Foo4942.Foo Foo4941.foo

    let tryGetFoo (foo: Foo4942) : Foo4941 option =
        match foo with
        | Foo4942.Foo foo -> Some foo
        | Foo4942.Bar -> None

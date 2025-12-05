namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4977 =
    | Foo of Foo4976
    | Bar

[<RequireQualifiedAccess>]
module Foo4977 =
    let foo: Foo4977 = Foo4977.Foo Foo4976.foo

    let tryGetFoo (foo: Foo4977) : Foo4976 option =
        match foo with
        | Foo4977.Foo foo -> Some foo
        | Foo4977.Bar -> None

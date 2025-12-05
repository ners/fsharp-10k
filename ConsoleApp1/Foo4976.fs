namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4976 =
    | Foo of Foo4975
    | Bar

[<RequireQualifiedAccess>]
module Foo4976 =
    let foo: Foo4976 = Foo4976.Foo Foo4975.foo

    let tryGetFoo (foo: Foo4976) : Foo4975 option =
        match foo with
        | Foo4976.Foo foo -> Some foo
        | Foo4976.Bar -> None

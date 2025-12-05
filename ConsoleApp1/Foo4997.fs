namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4997 =
    | Foo of Foo4996
    | Bar

[<RequireQualifiedAccess>]
module Foo4997 =
    let foo: Foo4997 = Foo4997.Foo Foo4996.foo

    let tryGetFoo (foo: Foo4997) : Foo4996 option =
        match foo with
        | Foo4997.Foo foo -> Some foo
        | Foo4997.Bar -> None

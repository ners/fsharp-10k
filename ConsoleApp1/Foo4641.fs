namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4641 =
    | Foo of Foo4640
    | Bar

[<RequireQualifiedAccess>]
module Foo4641 =
    let foo: Foo4641 = Foo4641.Foo Foo4640.foo

    let tryGetFoo (foo: Foo4641) : Foo4640 option =
        match foo with
        | Foo4641.Foo foo -> Some foo
        | Foo4641.Bar -> None

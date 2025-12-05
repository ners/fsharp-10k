namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4192 =
    | Foo of Foo4191
    | Bar

[<RequireQualifiedAccess>]
module Foo4192 =
    let foo: Foo4192 = Foo4192.Foo Foo4191.foo

    let tryGetFoo (foo: Foo4192) : Foo4191 option =
        match foo with
        | Foo4192.Foo foo -> Some foo
        | Foo4192.Bar -> None

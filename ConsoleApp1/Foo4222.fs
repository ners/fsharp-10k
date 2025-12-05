namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4222 =
    | Foo of Foo4221
    | Bar

[<RequireQualifiedAccess>]
module Foo4222 =
    let foo: Foo4222 = Foo4222.Foo Foo4221.foo

    let tryGetFoo (foo: Foo4222) : Foo4221 option =
        match foo with
        | Foo4222.Foo foo -> Some foo
        | Foo4222.Bar -> None

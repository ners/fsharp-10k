namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4088 =
    | Foo of Foo4087
    | Bar

[<RequireQualifiedAccess>]
module Foo4088 =
    let foo: Foo4088 = Foo4088.Foo Foo4087.foo

    let tryGetFoo (foo: Foo4088) : Foo4087 option =
        match foo with
        | Foo4088.Foo foo -> Some foo
        | Foo4088.Bar -> None

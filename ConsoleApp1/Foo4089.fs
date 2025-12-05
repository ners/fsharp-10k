namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4089 =
    | Foo of Foo4088
    | Bar

[<RequireQualifiedAccess>]
module Foo4089 =
    let foo: Foo4089 = Foo4089.Foo Foo4088.foo

    let tryGetFoo (foo: Foo4089) : Foo4088 option =
        match foo with
        | Foo4089.Foo foo -> Some foo
        | Foo4089.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4983 =
    | Foo of Foo4982
    | Bar

[<RequireQualifiedAccess>]
module Foo4983 =
    let foo: Foo4983 = Foo4983.Foo Foo4982.foo

    let tryGetFoo (foo: Foo4983) : Foo4982 option =
        match foo with
        | Foo4983.Foo foo -> Some foo
        | Foo4983.Bar -> None

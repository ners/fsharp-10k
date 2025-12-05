namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4939 =
    | Foo of Foo4938
    | Bar

[<RequireQualifiedAccess>]
module Foo4939 =
    let foo: Foo4939 = Foo4939.Foo Foo4938.foo

    let tryGetFoo (foo: Foo4939) : Foo4938 option =
        match foo with
        | Foo4939.Foo foo -> Some foo
        | Foo4939.Bar -> None

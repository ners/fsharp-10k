namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4940 =
    | Foo of Foo4939
    | Bar

[<RequireQualifiedAccess>]
module Foo4940 =
    let foo: Foo4940 = Foo4940.Foo Foo4939.foo

    let tryGetFoo (foo: Foo4940) : Foo4939 option =
        match foo with
        | Foo4940.Foo foo -> Some foo
        | Foo4940.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4944 =
    | Foo of Foo4943
    | Bar

[<RequireQualifiedAccess>]
module Foo4944 =
    let foo: Foo4944 = Foo4944.Foo Foo4943.foo

    let tryGetFoo (foo: Foo4944) : Foo4943 option =
        match foo with
        | Foo4944.Foo foo -> Some foo
        | Foo4944.Bar -> None

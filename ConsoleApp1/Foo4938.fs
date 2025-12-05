namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4938 =
    | Foo of Foo4937
    | Bar

[<RequireQualifiedAccess>]
module Foo4938 =
    let foo: Foo4938 = Foo4938.Foo Foo4937.foo

    let tryGetFoo (foo: Foo4938) : Foo4937 option =
        match foo with
        | Foo4938.Foo foo -> Some foo
        | Foo4938.Bar -> None

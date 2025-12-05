namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4243 =
    | Foo of Foo4242
    | Bar

[<RequireQualifiedAccess>]
module Foo4243 =
    let foo: Foo4243 = Foo4243.Foo Foo4242.foo

    let tryGetFoo (foo: Foo4243) : Foo4242 option =
        match foo with
        | Foo4243.Foo foo -> Some foo
        | Foo4243.Bar -> None

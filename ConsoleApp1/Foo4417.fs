namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4417 =
    | Foo of Foo4416
    | Bar

[<RequireQualifiedAccess>]
module Foo4417 =
    let foo: Foo4417 = Foo4417.Foo Foo4416.foo

    let tryGetFoo (foo: Foo4417) : Foo4416 option =
        match foo with
        | Foo4417.Foo foo -> Some foo
        | Foo4417.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4090 =
    | Foo of Foo4089
    | Bar

[<RequireQualifiedAccess>]
module Foo4090 =
    let foo: Foo4090 = Foo4090.Foo Foo4089.foo

    let tryGetFoo (foo: Foo4090) : Foo4089 option =
        match foo with
        | Foo4090.Foo foo -> Some foo
        | Foo4090.Bar -> None

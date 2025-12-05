namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4338 =
    | Foo of Foo4337
    | Bar

[<RequireQualifiedAccess>]
module Foo4338 =
    let foo: Foo4338 = Foo4338.Foo Foo4337.foo

    let tryGetFoo (foo: Foo4338) : Foo4337 option =
        match foo with
        | Foo4338.Foo foo -> Some foo
        | Foo4338.Bar -> None

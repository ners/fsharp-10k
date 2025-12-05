namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4283 =
    | Foo of Foo4282
    | Bar

[<RequireQualifiedAccess>]
module Foo4283 =
    let foo: Foo4283 = Foo4283.Foo Foo4282.foo

    let tryGetFoo (foo: Foo4283) : Foo4282 option =
        match foo with
        | Foo4283.Foo foo -> Some foo
        | Foo4283.Bar -> None

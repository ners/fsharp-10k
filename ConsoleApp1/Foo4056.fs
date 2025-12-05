namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4056 =
    | Foo of Foo4055
    | Bar

[<RequireQualifiedAccess>]
module Foo4056 =
    let foo: Foo4056 = Foo4056.Foo Foo4055.foo

    let tryGetFoo (foo: Foo4056) : Foo4055 option =
        match foo with
        | Foo4056.Foo foo -> Some foo
        | Foo4056.Bar -> None

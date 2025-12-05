namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4339 =
    | Foo of Foo4338
    | Bar

[<RequireQualifiedAccess>]
module Foo4339 =
    let foo: Foo4339 = Foo4339.Foo Foo4338.foo

    let tryGetFoo (foo: Foo4339) : Foo4338 option =
        match foo with
        | Foo4339.Foo foo -> Some foo
        | Foo4339.Bar -> None

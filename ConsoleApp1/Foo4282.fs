namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4282 =
    | Foo of Foo4281
    | Bar

[<RequireQualifiedAccess>]
module Foo4282 =
    let foo: Foo4282 = Foo4282.Foo Foo4281.foo

    let tryGetFoo (foo: Foo4282) : Foo4281 option =
        match foo with
        | Foo4282.Foo foo -> Some foo
        | Foo4282.Bar -> None

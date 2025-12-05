namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4478 =
    | Foo of Foo4477
    | Bar

[<RequireQualifiedAccess>]
module Foo4478 =
    let foo: Foo4478 = Foo4478.Foo Foo4477.foo

    let tryGetFoo (foo: Foo4478) : Foo4477 option =
        match foo with
        | Foo4478.Foo foo -> Some foo
        | Foo4478.Bar -> None

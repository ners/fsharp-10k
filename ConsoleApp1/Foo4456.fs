namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4456 =
    | Foo of Foo4455
    | Bar

[<RequireQualifiedAccess>]
module Foo4456 =
    let foo: Foo4456 = Foo4456.Foo Foo4455.foo

    let tryGetFoo (foo: Foo4456) : Foo4455 option =
        match foo with
        | Foo4456.Foo foo -> Some foo
        | Foo4456.Bar -> None

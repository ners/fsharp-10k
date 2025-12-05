namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4651 =
    | Foo of Foo4650
    | Bar

[<RequireQualifiedAccess>]
module Foo4651 =
    let foo: Foo4651 = Foo4651.Foo Foo4650.foo

    let tryGetFoo (foo: Foo4651) : Foo4650 option =
        match foo with
        | Foo4651.Foo foo -> Some foo
        | Foo4651.Bar -> None

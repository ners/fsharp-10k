namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4029 =
    | Foo of Foo4028
    | Bar

[<RequireQualifiedAccess>]
module Foo4029 =
    let foo: Foo4029 = Foo4029.Foo Foo4028.foo

    let tryGetFoo (foo: Foo4029) : Foo4028 option =
        match foo with
        | Foo4029.Foo foo -> Some foo
        | Foo4029.Bar -> None

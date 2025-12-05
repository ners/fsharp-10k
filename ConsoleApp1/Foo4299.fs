namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4299 =
    | Foo of Foo4298
    | Bar

[<RequireQualifiedAccess>]
module Foo4299 =
    let foo: Foo4299 = Foo4299.Foo Foo4298.foo

    let tryGetFoo (foo: Foo4299) : Foo4298 option =
        match foo with
        | Foo4299.Foo foo -> Some foo
        | Foo4299.Bar -> None

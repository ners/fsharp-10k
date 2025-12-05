namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4530 =
    | Foo of Foo4529
    | Bar

[<RequireQualifiedAccess>]
module Foo4530 =
    let foo: Foo4530 = Foo4530.Foo Foo4529.foo

    let tryGetFoo (foo: Foo4530) : Foo4529 option =
        match foo with
        | Foo4530.Foo foo -> Some foo
        | Foo4530.Bar -> None

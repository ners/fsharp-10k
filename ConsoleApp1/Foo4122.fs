namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4122 =
    | Foo of Foo4121
    | Bar

[<RequireQualifiedAccess>]
module Foo4122 =
    let foo: Foo4122 = Foo4122.Foo Foo4121.foo

    let tryGetFoo (foo: Foo4122) : Foo4121 option =
        match foo with
        | Foo4122.Foo foo -> Some foo
        | Foo4122.Bar -> None

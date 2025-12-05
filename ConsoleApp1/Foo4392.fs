namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4392 =
    | Foo of Foo4391
    | Bar

[<RequireQualifiedAccess>]
module Foo4392 =
    let foo: Foo4392 = Foo4392.Foo Foo4391.foo

    let tryGetFoo (foo: Foo4392) : Foo4391 option =
        match foo with
        | Foo4392.Foo foo -> Some foo
        | Foo4392.Bar -> None

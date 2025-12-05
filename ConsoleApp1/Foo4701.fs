namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4701 =
    | Foo of Foo4700
    | Bar

[<RequireQualifiedAccess>]
module Foo4701 =
    let foo: Foo4701 = Foo4701.Foo Foo4700.foo

    let tryGetFoo (foo: Foo4701) : Foo4700 option =
        match foo with
        | Foo4701.Foo foo -> Some foo
        | Foo4701.Bar -> None

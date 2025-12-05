namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4369 =
    | Foo of Foo4368
    | Bar

[<RequireQualifiedAccess>]
module Foo4369 =
    let foo: Foo4369 = Foo4369.Foo Foo4368.foo

    let tryGetFoo (foo: Foo4369) : Foo4368 option =
        match foo with
        | Foo4369.Foo foo -> Some foo
        | Foo4369.Bar -> None

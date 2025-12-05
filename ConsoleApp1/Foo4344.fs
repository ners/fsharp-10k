namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4344 =
    | Foo of Foo4343
    | Bar

[<RequireQualifiedAccess>]
module Foo4344 =
    let foo: Foo4344 = Foo4344.Foo Foo4343.foo

    let tryGetFoo (foo: Foo4344) : Foo4343 option =
        match foo with
        | Foo4344.Foo foo -> Some foo
        | Foo4344.Bar -> None

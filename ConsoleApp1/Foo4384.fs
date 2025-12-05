namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4384 =
    | Foo of Foo4383
    | Bar

[<RequireQualifiedAccess>]
module Foo4384 =
    let foo: Foo4384 = Foo4384.Foo Foo4383.foo

    let tryGetFoo (foo: Foo4384) : Foo4383 option =
        match foo with
        | Foo4384.Foo foo -> Some foo
        | Foo4384.Bar -> None

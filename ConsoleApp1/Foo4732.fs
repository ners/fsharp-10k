namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4732 =
    | Foo of Foo4731
    | Bar

[<RequireQualifiedAccess>]
module Foo4732 =
    let foo: Foo4732 = Foo4732.Foo Foo4731.foo

    let tryGetFoo (foo: Foo4732) : Foo4731 option =
        match foo with
        | Foo4732.Foo foo -> Some foo
        | Foo4732.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4013 =
    | Foo of Foo4012
    | Bar

[<RequireQualifiedAccess>]
module Foo4013 =
    let foo: Foo4013 = Foo4013.Foo Foo4012.foo

    let tryGetFoo (foo: Foo4013) : Foo4012 option =
        match foo with
        | Foo4013.Foo foo -> Some foo
        | Foo4013.Bar -> None

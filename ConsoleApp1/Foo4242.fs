namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4242 =
    | Foo of Foo4241
    | Bar

[<RequireQualifiedAccess>]
module Foo4242 =
    let foo: Foo4242 = Foo4242.Foo Foo4241.foo

    let tryGetFoo (foo: Foo4242) : Foo4241 option =
        match foo with
        | Foo4242.Foo foo -> Some foo
        | Foo4242.Bar -> None

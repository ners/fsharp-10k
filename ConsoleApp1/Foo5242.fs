namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5242 =
    | Foo of Foo5241
    | Bar

[<RequireQualifiedAccess>]
module Foo5242 =
    let foo: Foo5242 = Foo5242.Foo Foo5241.foo

    let tryGetFoo (foo: Foo5242) : Foo5241 option =
        match foo with
        | Foo5242.Foo foo -> Some foo
        | Foo5242.Bar -> None

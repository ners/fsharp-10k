namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4012 =
    | Foo of Foo4011
    | Bar

[<RequireQualifiedAccess>]
module Foo4012 =
    let foo: Foo4012 = Foo4012.Foo Foo4011.foo

    let tryGetFoo (foo: Foo4012) : Foo4011 option =
        match foo with
        | Foo4012.Foo foo -> Some foo
        | Foo4012.Bar -> None

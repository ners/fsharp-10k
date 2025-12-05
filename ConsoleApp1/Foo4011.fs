namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4011 =
    | Foo of Foo4010
    | Bar

[<RequireQualifiedAccess>]
module Foo4011 =
    let foo: Foo4011 = Foo4011.Foo Foo4010.foo

    let tryGetFoo (foo: Foo4011) : Foo4010 option =
        match foo with
        | Foo4011.Foo foo -> Some foo
        | Foo4011.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4818 =
    | Foo of Foo4817
    | Bar

[<RequireQualifiedAccess>]
module Foo4818 =
    let foo: Foo4818 = Foo4818.Foo Foo4817.foo

    let tryGetFoo (foo: Foo4818) : Foo4817 option =
        match foo with
        | Foo4818.Foo foo -> Some foo
        | Foo4818.Bar -> None

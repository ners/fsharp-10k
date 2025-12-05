namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4053 =
    | Foo of Foo4052
    | Bar

[<RequireQualifiedAccess>]
module Foo4053 =
    let foo: Foo4053 = Foo4053.Foo Foo4052.foo

    let tryGetFoo (foo: Foo4053) : Foo4052 option =
        match foo with
        | Foo4053.Foo foo -> Some foo
        | Foo4053.Bar -> None

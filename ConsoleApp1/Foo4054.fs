namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4054 =
    | Foo of Foo4053
    | Bar

[<RequireQualifiedAccess>]
module Foo4054 =
    let foo: Foo4054 = Foo4054.Foo Foo4053.foo

    let tryGetFoo (foo: Foo4054) : Foo4053 option =
        match foo with
        | Foo4054.Foo foo -> Some foo
        | Foo4054.Bar -> None

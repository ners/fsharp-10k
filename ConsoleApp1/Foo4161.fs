namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4161 =
    | Foo of Foo4160
    | Bar

[<RequireQualifiedAccess>]
module Foo4161 =
    let foo: Foo4161 = Foo4161.Foo Foo4160.foo

    let tryGetFoo (foo: Foo4161) : Foo4160 option =
        match foo with
        | Foo4161.Foo foo -> Some foo
        | Foo4161.Bar -> None

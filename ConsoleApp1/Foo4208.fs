namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4208 =
    | Foo of Foo4207
    | Bar

[<RequireQualifiedAccess>]
module Foo4208 =
    let foo: Foo4208 = Foo4208.Foo Foo4207.foo

    let tryGetFoo (foo: Foo4208) : Foo4207 option =
        match foo with
        | Foo4208.Foo foo -> Some foo
        | Foo4208.Bar -> None

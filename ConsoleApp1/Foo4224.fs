namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4224 =
    | Foo of Foo4223
    | Bar

[<RequireQualifiedAccess>]
module Foo4224 =
    let foo: Foo4224 = Foo4224.Foo Foo4223.foo

    let tryGetFoo (foo: Foo4224) : Foo4223 option =
        match foo with
        | Foo4224.Foo foo -> Some foo
        | Foo4224.Bar -> None

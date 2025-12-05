namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4533 =
    | Foo of Foo4532
    | Bar

[<RequireQualifiedAccess>]
module Foo4533 =
    let foo: Foo4533 = Foo4533.Foo Foo4532.foo

    let tryGetFoo (foo: Foo4533) : Foo4532 option =
        match foo with
        | Foo4533.Foo foo -> Some foo
        | Foo4533.Bar -> None

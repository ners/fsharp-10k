namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4532 =
    | Foo of Foo4531
    | Bar

[<RequireQualifiedAccess>]
module Foo4532 =
    let foo: Foo4532 = Foo4532.Foo Foo4531.foo

    let tryGetFoo (foo: Foo4532) : Foo4531 option =
        match foo with
        | Foo4532.Foo foo -> Some foo
        | Foo4532.Bar -> None

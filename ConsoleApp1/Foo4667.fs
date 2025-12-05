namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4667 =
    | Foo of Foo4666
    | Bar

[<RequireQualifiedAccess>]
module Foo4667 =
    let foo: Foo4667 = Foo4667.Foo Foo4666.foo

    let tryGetFoo (foo: Foo4667) : Foo4666 option =
        match foo with
        | Foo4667.Foo foo -> Some foo
        | Foo4667.Bar -> None

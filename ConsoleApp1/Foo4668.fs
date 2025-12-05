namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4668 =
    | Foo of Foo4667
    | Bar

[<RequireQualifiedAccess>]
module Foo4668 =
    let foo: Foo4668 = Foo4668.Foo Foo4667.foo

    let tryGetFoo (foo: Foo4668) : Foo4667 option =
        match foo with
        | Foo4668.Foo foo -> Some foo
        | Foo4668.Bar -> None

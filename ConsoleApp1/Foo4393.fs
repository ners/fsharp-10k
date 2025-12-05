namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4393 =
    | Foo of Foo4392
    | Bar

[<RequireQualifiedAccess>]
module Foo4393 =
    let foo: Foo4393 = Foo4393.Foo Foo4392.foo

    let tryGetFoo (foo: Foo4393) : Foo4392 option =
        match foo with
        | Foo4393.Foo foo -> Some foo
        | Foo4393.Bar -> None

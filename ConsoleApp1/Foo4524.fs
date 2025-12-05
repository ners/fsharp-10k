namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4524 =
    | Foo of Foo4523
    | Bar

[<RequireQualifiedAccess>]
module Foo4524 =
    let foo: Foo4524 = Foo4524.Foo Foo4523.foo

    let tryGetFoo (foo: Foo4524) : Foo4523 option =
        match foo with
        | Foo4524.Foo foo -> Some foo
        | Foo4524.Bar -> None

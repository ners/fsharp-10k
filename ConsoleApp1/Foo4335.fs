namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4335 =
    | Foo of Foo4334
    | Bar

[<RequireQualifiedAccess>]
module Foo4335 =
    let foo: Foo4335 = Foo4335.Foo Foo4334.foo

    let tryGetFoo (foo: Foo4335) : Foo4334 option =
        match foo with
        | Foo4335.Foo foo -> Some foo
        | Foo4335.Bar -> None

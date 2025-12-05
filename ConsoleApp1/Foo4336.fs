namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4336 =
    | Foo of Foo4335
    | Bar

[<RequireQualifiedAccess>]
module Foo4336 =
    let foo: Foo4336 = Foo4336.Foo Foo4335.foo

    let tryGetFoo (foo: Foo4336) : Foo4335 option =
        match foo with
        | Foo4336.Foo foo -> Some foo
        | Foo4336.Bar -> None

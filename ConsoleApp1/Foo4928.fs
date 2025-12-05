namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4928 =
    | Foo of Foo4927
    | Bar

[<RequireQualifiedAccess>]
module Foo4928 =
    let foo: Foo4928 = Foo4928.Foo Foo4927.foo

    let tryGetFoo (foo: Foo4928) : Foo4927 option =
        match foo with
        | Foo4928.Foo foo -> Some foo
        | Foo4928.Bar -> None

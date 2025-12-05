namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4927 =
    | Foo of Foo4926
    | Bar

[<RequireQualifiedAccess>]
module Foo4927 =
    let foo: Foo4927 = Foo4927.Foo Foo4926.foo

    let tryGetFoo (foo: Foo4927) : Foo4926 option =
        match foo with
        | Foo4927.Foo foo -> Some foo
        | Foo4927.Bar -> None

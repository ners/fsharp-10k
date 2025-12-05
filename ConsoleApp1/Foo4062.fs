namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4062 =
    | Foo of Foo4061
    | Bar

[<RequireQualifiedAccess>]
module Foo4062 =
    let foo: Foo4062 = Foo4062.Foo Foo4061.foo

    let tryGetFoo (foo: Foo4062) : Foo4061 option =
        match foo with
        | Foo4062.Foo foo -> Some foo
        | Foo4062.Bar -> None

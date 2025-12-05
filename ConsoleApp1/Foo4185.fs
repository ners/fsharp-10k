namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4185 =
    | Foo of Foo4184
    | Bar

[<RequireQualifiedAccess>]
module Foo4185 =
    let foo: Foo4185 = Foo4185.Foo Foo4184.foo

    let tryGetFoo (foo: Foo4185) : Foo4184 option =
        match foo with
        | Foo4185.Foo foo -> Some foo
        | Foo4185.Bar -> None

namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4184 =
    | Foo of Foo4183
    | Bar

[<RequireQualifiedAccess>]
module Foo4184 =
    let foo: Foo4184 = Foo4184.Foo Foo4183.foo

    let tryGetFoo (foo: Foo4184) : Foo4183 option =
        match foo with
        | Foo4184.Foo foo -> Some foo
        | Foo4184.Bar -> None
